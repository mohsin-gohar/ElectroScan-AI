using System.Security.Claims;
using System.Text;
using Electroscann_ai.Data;
using Electroscann_ai.Models.ViewModels;
using ElectroScanAI.Models.Entities;
using ElectroScanAI.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Electroscann_ai.Controllers;

[Authorize(Roles = nameof(UserRole.Admin))]
public class DashboardController : Controller
{
    private readonly ElectroscannDbContext _db;

    public DashboardController(ElectroscannDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var lastMonthStart = monthStart.AddMonths(-1);
        var windowStart = monthStart.AddMonths(-7);

        var paidPayments = await _db.Payments
            .Where(p => p.Status == PaymentStatus.Paid && p.PaymentDate >= windowStart)
            .ToListAsync();

        var monthly = new List<MonthlyPoint>();
        for (var i = 0; i < 8; i++)
        {
            var month = windowStart.AddMonths(i);
            var rows = paidPayments.Where(p => p.PaymentDate.Year == month.Year && p.PaymentDate.Month == month.Month).ToList();
            monthly.Add(new MonthlyPoint
            {
                Label = month.ToString("MMM"),
                Amount = rows.Count > 0 ? rows.Sum(r => r.Amount) : 0,
                Count = rows.Count
            });
        }

        var peak = monthly.Count == 0 ? 0 : monthly.Max(m => m.Amount);
        foreach (var point in monthly)
        {
            point.HeightPercent = peak <= 0 ? 0 : Math.Round((double)(point.Amount / peak) * 100, 1);
        }

        var paidTotal = await _db.Payments
            .Where(p => p.Status == PaymentStatus.Paid)
            .SumAsync(p => p.Amount);

        var roleCounts = await _db.Users
            .GroupBy(u => u.Role)
            .Select(g => new { Role = g.Key, Count = g.Count() })
            .ToListAsync();

        var model = new AdminDashboardViewModel
        {
            TotalUsers = await _db.Users.CountAsync(),
            TotalElectricians = await _db.Electricians.CountAsync(),
            TotalCompanies = await _db.Companies.CountAsync(),
            TotalJobs = await _db.Jobs.CountAsync(),
            OpenJobs = await _db.Jobs.CountAsync(j => j.Status == JobStatus.Open),
            PendingApplications = await _db.JobApplications.CountAsync(a => a.Status == ApplicationStatus.Pending),
            TotalRevenue = paidTotal,
            RevenueThisMonth = monthly[^1].Amount,
            RevenueLastMonth = monthly[^2].Amount,
            ActiveSubscriptions = await _db.Subscriptions.CountAsync(s => s.Status == SubscriptionStatus.Active),
            ScansThisMonth = await _db.AIScans.CountAsync(s => s.CreatedAt >= monthStart),
            AverageHealthScore = await _db.AIScans.AnyAsync()
                ? Math.Round(await _db.AIScans.AverageAsync(s => (double)s.HealthScore), 1)
                : 0,
            NewUsersThisMonth = await _db.Users.CountAsync(u => u.CreatedAt >= monthStart),
            UnreadMessages = await _db.ContactMessages.CountAsync(m => !m.IsRead),
            MonthlyRevenue = monthly,
            RevenuePeak = peak,
            RecentUsers = await _db.Users.OrderByDescending(u => u.CreatedAt).Take(6).ToListAsync(),
            RecentActivity = await _db.ActivityLogs.Include(a => a.User).OrderByDescending(a => a.CreatedAt).Take(8).ToListAsync(),
            RecentScans = await _db.AIScans.Include(s => s.User).OrderByDescending(s => s.CreatedAt).Take(5).ToListAsync(),
            RoleDistribution = roleCounts
                .OrderByDescending(x => x.Count)
                .Select(x => (x.Role.ToString(), x.Count))
                .ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Users(string? q, string? role)
    {
        var query = _db.Users
            .Include(u => u.ElectricianProfile)
            .Include(u => u.CompanyProfile)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(u => u.FullName.Contains(q.Trim()) || u.Email.Contains(q.Trim()));
        }

        if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<UserRole>(role, out var parsed))
        {
            query = query.Where(u => u.Role == parsed);
        }

        ViewBag.Search = q;
        ViewBag.Role = role;
        var users = await query.OrderByDescending(u => u.CreatedAt).ToListAsync();
        return View(users);
    }

    [HttpGet]
    public async Task<IActionResult> Electricians()
    {
        var electricians = await _db.Electricians
            .Include(e => e.User)
            .OrderByDescending(e => e.Rating)
            .ThenByDescending(e => e.TotalJobsCompleted)
            .ToListAsync();

        return View(electricians);
    }

    [HttpGet]
    public async Task<IActionResult> Companies()
    {
        var companies = await _db.Companies
            .Include(c => c.User)
            .Include(c => c.Jobs)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return View(companies);
    }

    [HttpGet]
    public async Task<IActionResult> Jobs()
    {
        var jobs = await _db.Jobs
            .Include(j => j.Company)
            .Include(j => j.JobApplications)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();

        return View(jobs);
    }

    [HttpGet]
    public async Task<IActionResult> Subscriptions()
    {
        var subscriptions = await _db.Subscriptions
            .Include(s => s.User)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        ViewBag.Mrr = subscriptions.Where(s => s.Status == SubscriptionStatus.Active).Sum(s => s.Amount);
        ViewBag.Active = subscriptions.Count(s => s.Status == SubscriptionStatus.Active);
        ViewBag.Trials = subscriptions.Count(s => s.Status == SubscriptionStatus.Trial);

        return View(subscriptions);
    }

    [HttpGet]
    public async Task<IActionResult> Revenue()
    {
        var payments = await _db.Payments
            .Where(p => p.Status == PaymentStatus.Paid)
            .OrderByDescending(p => p.PaymentDate)
            .Take(60)
            .ToListAsync();

        var grouped = payments
            .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
            .OrderByDescending(g => g.Key.Year).ThenByDescending(g => g.Key.Month)
            .Select(g => new MonthlyPoint
            {
                Label = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                Amount = g.Sum(p => p.Amount),
                Count = g.Count()
            })
            .ToList();

        var peak = grouped.Count == 0 ? 0 : grouped.Max(g => g.Amount);
        foreach (var point in grouped)
        {
            point.HeightPercent = peak <= 0 ? 0 : Math.Round((double)(point.Amount / peak) * 100, 1);
        }

        ViewBag.Monthly = grouped;
        ViewBag.Total = grouped.Sum(g => g.Amount);
        ViewBag.PaidCount = grouped.Count(g => g.Amount > 0);
        ViewBag.Average = grouped.Count == 0 ? 0 : Math.Round(grouped.Average(g => g.Amount), 2);

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> AIScans()
    {
        var scans = await _db.AIScans
            .Include(s => s.User)
            .Include(s => s.Results)
            .OrderByDescending(s => s.CreatedAt)
            .Take(60)
            .ToListAsync();

        ViewBag.AverageScore = scans.Count == 0 ? 0 : Math.Round(scans.Average(s => s.HealthScore), 1);
        ViewBag.Critical = scans.Count(s => s.RiskLevel == RiskLevel.Critical);
        ViewBag.HighRisk = scans.Count(s => s.RiskLevel == RiskLevel.High);

        return View(scans);
    }

    [HttpGet]
    public async Task<IActionResult> Messages()
    {
        var messages = await _db.ContactMessages
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        return View(messages);
    }

    [HttpGet]
    public IActionResult Settings()
    {
        var model = new SettingsViewModel
        {
            TotalUsers = _db.Users.Count(),
            Environment = HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().EnvironmentName,
            DatabaseProvider = _db.Database.ProviderName?.Contains("Sqlite") == true ? "SQLite" : "SQL Server"
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ExportUsers()
    {
        var users = await _db.Users.OrderBy(u => u.Id).ToListAsync();
        var csv = new StringBuilder();
        csv.AppendLine("Id,FullName,Email,Role,Status,Phone,CreatedAt,LastLoginAt");

        foreach (var user in users)
        {
            csv.AppendLine(string.Join(",",
                user.Id,
                Escape(user.FullName),
                Escape(user.Email),
                user.Role,
                user.IsActive ? "Active" : "Suspended",
                Escape(user.Phone ?? string.Empty),
                user.CreatedAt.ToString("yyyy-MM-dd"),
                user.LastLoginAt?.ToString("yyyy-MM-dd HH:mm") ?? string.Empty));
        }

        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", $"electroscan-users-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUserRequest request)
    {
        if (request is null || request.Id <= 0)
        {
            return Json(new { success = false, message = "Invalid request." });
        }

        var user = await _db.Users.FindAsync(request.Id);
        if (user is null)
        {
            return Json(new { success = false, message = "User not found." });
        }

        var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(email) && await _db.Users.AnyAsync(u => u.Email == email && u.Id != user.Id))
        {
            return Json(new { success = false, message = "That email is already in use." });
        }

        if (!string.IsNullOrWhiteSpace(request.FullName))
        {
            user.FullName = request.FullName.Trim();
        }

        if (!string.IsNullOrWhiteSpace(email))
        {
            user.Email = email;
        }

        if (Enum.TryParse<UserRole>(request.Role, true, out var role))
        {
            user.Role = role;
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            user.IsActive = request.Status.Equals("Active", StringComparison.OrdinalIgnoreCase);
        }

        _db.ActivityLogs.Add(new ActivityLog
        {
            UserId = CurrentUserId(),
            Action = "Updated user",
            Details = $"{user.FullName} ({user.Role})",
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        });

        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "User updated." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            return Json(new { success = false, message = "User not found." });
        }

        if (user.Id == CurrentUserId())
        {
            return Json(new { success = false, message = "You cannot delete your own account." });
        }

        if (user.Role == UserRole.Admin && await _db.Users.CountAsync(u => u.Role == UserRole.Admin) <= 1)
        {
            return Json(new { success = false, message = "At least one administrator must remain." });
        }

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "User deleted." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkMessageRead(int id)
    {
        var message = await _db.ContactMessages.FindAsync(id);
        if (message is null)
        {
            return Json(new { success = false });
        }

        message.IsRead = true;
        await _db.SaveChangesAsync();
        return Json(new { success = true });
    }

    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static string Escape(string value) => $"\"{value.Replace("\"", "\"\"")}\"";

    public class UpdateUserRequest
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public string? Status { get; set; }
    }
}
