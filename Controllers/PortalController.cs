using System.Security.Claims;
using Electroscann_ai.Data;
using Electroscann_ai.Models.ViewModels;
using ElectroScanAI.Models.Entities;
using ElectroScanAI.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppUser = ElectroScanAI.Models.Entities.User;

namespace Electroscann_ai.Controllers;

[Authorize]
public class PortalController : Controller
{
    private readonly ElectroscannDbContext _db;

    public PortalController(ElectroscannDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _db.Users
            .Include(u => u.ElectricianProfile)
            .Include(u => u.CompanyProfile)
            .FirstOrDefaultAsync(u => u.Id == CurrentUserId());

        if (user is null)
        {
            return Challenge();
        }

        if (user.Role == UserRole.Admin)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        var model = new PortalDashboardViewModel
        {
            User = user,
            Electrician = user.ElectricianProfile,
            Company = user.CompanyProfile
        };

        model.Subscription = await _db.Subscriptions
            .Where(s => s.UserId == user.Id)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync();

        model.UnreadMessages = await _db.Messages.CountAsync(m => m.ReceiverId == user.Id && !m.IsRead);
        model.UnreadNotifications = await _db.Notifications.CountAsync(n => n.UserId == user.Id && !n.IsRead);

        model.RecentMessages = await _db.Messages
            .Include(m => m.Sender)
            .Where(m => m.ReceiverId == user.Id)
            .OrderByDescending(m => m.CreatedAt)
            .Take(4)
            .ToListAsync();

        model.Notifications = await _db.Notifications
            .Where(n => n.UserId == user.Id)
            .OrderByDescending(n => n.CreatedAt)
            .Take(5)
            .ToListAsync();

        model.Scans = await _db.AIScans
            .Where(s => s.UserId == user.Id)
            .OrderByDescending(s => s.CreatedAt)
            .Take(5)
            .ToListAsync();

        model.AverageHealthScore = model.Scans.Count == 0
            ? 0
            : Math.Round(model.Scans.Average(s => s.HealthScore), 1);

        model.SpendThisYear = (await _db.Payments
            .Where(p => p.UserId == user.Id && p.Status == PaymentStatus.Paid)
            .Select(p => p.Amount)
            .ToListAsync()).Sum();

        model.RecommendedJobs = await _db.Jobs
            .Include(j => j.Company)
            .Where(j => j.Status == JobStatus.Open)
            .OrderByDescending(j => j.CreatedAt)
            .Take(4)
            .ToListAsync();

        if (user.Role == UserRole.Electrician && user.ElectricianProfile is not null)
        {
            var electricianId = user.ElectricianProfile.Id;

            model.Applications = await _db.JobApplications
                .Include(a => a.Job).ThenInclude(j => j.Company)
                .Where(a => a.ElectricianId == electricianId)
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .ToListAsync();
        }
        else if (user.Role == UserRole.Company && user.CompanyProfile is not null)
        {
            var companyId = user.CompanyProfile.Id;

            model.CompanyJobs = await _db.Jobs
                .Include(j => j.JobApplications)
                .Where(j => j.CompanyId == companyId)
                .OrderByDescending(j => j.CreatedAt)
                .Take(5)
                .ToListAsync();

            model.ReceivedApplications = await _db.JobApplications
                .Include(a => a.Electrician).ThenInclude(e => e.User)
                .Include(a => a.Job)
                .Where(a => a.Job.CompanyId == companyId)
                .OrderByDescending(a => a.CreatedAt)
                .Take(6)
                .ToListAsync();

            model.TopTalent = await _db.Electricians
                .Include(e => e.User)
                .Where(e => e.IsVerified)
                .OrderByDescending(e => e.Rating)
                .Take(4)
                .ToListAsync();
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Applications()
    {
        var user = await _db.Users
            .Include(u => u.ElectricianProfile)
            .Include(u => u.CompanyProfile)
            .FirstOrDefaultAsync(u => u.Id == CurrentUserId());

        if (user is null) return Challenge();

        if (user.Role == UserRole.Electrician && user.ElectricianProfile is not null)
        {
            ViewBag.Mode = "sent";
            var sent = await _db.JobApplications
                .Include(a => a.Job).ThenInclude(j => j.Company)
                .Where(a => a.ElectricianId == user.ElectricianProfile.Id)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
            return View(sent);
        }

        if (user.Role == UserRole.Company && user.CompanyProfile is not null)
        {
            ViewBag.Mode = "received";
            var received = await _db.JobApplications
                .Include(a => a.Electrician).ThenInclude(e => e.User)
                .Include(a => a.Job)
                .Where(a => a.Job.CompanyId == user.CompanyProfile.Id)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
            return View(received);
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = nameof(UserRole.Company))]
    [HttpGet]
    public async Task<IActionResult> MyJobs()
    {
        var company = await CurrentCompanyAsync();
        if (company is null) return Forbid();

        var jobs = await _db.Jobs
            .Include(j => j.JobApplications)
            .Where(j => j.CompanyId == company.Id)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();

        return View(jobs);
    }

    [Authorize(Roles = nameof(UserRole.Company))]
    [HttpGet]
    public IActionResult PostJob() => View(new Job
    {
        JobType = "Contract",
        Urgency = "Standard",
        Category = "Installation",
        Deadline = DateTime.UtcNow.AddDays(30)
    });

    [Authorize(Roles = nameof(UserRole.Company))]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PostJob(Job job)
    {
        var company = await CurrentCompanyAsync();
        if (company is null) return Forbid();

        ModelState.Remove(nameof(Job.Company));
        ModelState.Remove(nameof(Job.CompanyId));
        ModelState.Remove(nameof(Job.Status));

        if (job.Budget <= 0)
        {
            ModelState.AddModelError(nameof(Job.Budget), "Enter a budget greater than zero.");
        }

        if (!ModelState.IsValid)
        {
            return View(job);
        }

        job.CompanyId = company.Id;
        job.Company = null!;
        job.Status = JobStatus.Open;
        job.CreatedAt = DateTime.UtcNow;
        job.Deadline = job.Deadline ?? DateTime.UtcNow.AddDays(30);

        _db.Jobs.Add(job);
        _db.ActivityLogs.Add(new ActivityLog
        {
            UserId = CurrentUserId(),
            Action = "Posted a job",
            Details = job.Title,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        });

        await _db.SaveChangesAsync();

        TempData["Success"] = "Job published. Matching electricians can now apply.";
        return RedirectToAction(nameof(MyJobs));
    }

    [Authorize(Roles = nameof(UserRole.Company))]
    [HttpGet]
    public async Task<IActionResult> Talent(string? q)
    {
        var query = _db.Electricians.Include(e => e.User).AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = $"%{q.Trim()}%";
            query = query.Where(e =>
                EF.Functions.Like(e.Specialty, term) ||
                EF.Functions.Like(e.User.FullName, term) ||
                EF.Functions.Like(e.City ?? string.Empty, term));
        }

        ViewBag.Search = q;
        return View(await query.OrderByDescending(e => e.Rating).ThenByDescending(e => e.TotalJobsCompleted).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Messages(string tab = "inbox")
    {
        var userId = CurrentUserId();

        var model = new MessageCenterViewModel
        {
            Tab = tab == "sent" ? "sent" : "inbox",
            Inbox = await _db.Messages
                .Include(m => m.Sender)
                .Where(m => m.ReceiverId == userId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync(),
            Sent = await _db.Messages
                .Include(m => m.Receiver)
                .Where(m => m.SenderId == userId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync(),
            Recipients = await _db.Users
                .Where(u => u.Id != userId && u.IsActive)
                .OrderBy(u => u.FullName)
                .ToListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Compose(int receiverId, string subject, string body)
    {
        if (receiverId <= 0 || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(body))
        {
            TempData["Error"] = "Add a recipient, subject and message.";
            return RedirectToAction(nameof(Messages));
        }

        var senderId = CurrentUserId();
        if (receiverId == senderId)
        {
            TempData["Error"] = "You cannot message yourself.";
            return RedirectToAction(nameof(Messages));
        }

        _db.Messages.Add(new Message
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Subject = subject.Trim(),
            Body = body.Trim(),
            CreatedAt = DateTime.UtcNow
        });

        _db.Notifications.Add(new Notification
        {
            UserId = receiverId,
            Title = "New message",
            Body = subject.Trim(),
            Type = "info",
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        TempData["Success"] = "Message sent.";
        return RedirectToAction(nameof(Messages), new { tab = "sent" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id)
    {
        var userId = CurrentUserId();
        var message = await _db.Messages.FirstOrDefaultAsync(m => m.Id == id && m.ReceiverId == userId);

        if (message is not null)
        {
            message.IsRead = true;
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Messages));
    }

    [HttpGet]
    public async Task<IActionResult> Subscription()
    {
        var userId = CurrentUserId();
        var subscription = await _db.Subscriptions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync();

        ViewBag.Payments = await _db.Payments
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.PaymentDate)
            .Take(10)
            .ToListAsync();

        return View(subscription);
    }

    [HttpGet]
    public async Task<IActionResult> Notifications()
    {
        var userId = CurrentUserId();
        var notifications = await _db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return View(notifications);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        var userId = CurrentUserId();
        var unread = await _db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();

        foreach (var notification in unread)
        {
            notification.IsRead = true;
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Notifications));
    }

    [Authorize(Roles = nameof(UserRole.Company))]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateApplicationStatus(int id, ApplicationStatus status)
    {
        var company = await CurrentCompanyAsync();
        if (company is null) return Forbid();

        var application = await _db.JobApplications
            .Include(a => a.Job)
            .Include(a => a.Electrician)
            .FirstOrDefaultAsync(a => a.Id == id && a.Job.CompanyId == company.Id);

        if (application is null)
        {
            TempData["Error"] = "Application not found.";
            return RedirectToAction(nameof(Applications));
        }

        application.Status = status;

        _db.Notifications.Add(new Notification
        {
            UserId = application.Electrician.UserId,
            Title = "Application update",
            Body = $"{application.Job.Title}: {status}",
            Type = status == ApplicationStatus.Accepted ? "success" : "info",
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        TempData["Success"] = "Application status updated.";
        return RedirectToAction(nameof(Applications));
    }

    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<Company?> CurrentCompanyAsync()
    {
        var userId = CurrentUserId();
        return await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
    }
}
