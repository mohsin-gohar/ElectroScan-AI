using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using ElectroScanAI.Data;
using ElectroScanAI.Models;
using ElectroScanAI.Models.Enums;
using ElectroScanAI.Models.Entities;

namespace ElectroScanAI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ElectroscannDbContext _context;

        public DashboardController(ElectroscannDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 10;
            ViewBag.PageSize = pageSize;
            var usersQuery = _context.Users.OrderByDescending(u => u.CreatedAt).AsQueryable();
            var electriciansQuery = _context.Electricians.Include(e => e.User).OrderByDescending(e => e.CreatedAt).AsQueryable();
            var companiesQuery = _context.Companies.Include(c => c.User).OrderByDescending(c => c.CreatedAt).AsQueryable();
            var jobsQuery = _context.Jobs.Include(j => j.Company).OrderByDescending(j => j.CreatedAt).AsQueryable();
            var paymentsQuery = _context.Payments.Where(p => p.Status == PaymentStatus.Paid).OrderByDescending(p => p.PaymentDate).AsQueryable();
            var appsQuery = _context.JobApplications.Where(ja => ja.Status == "Pending").OrderByDescending(ja => ja.AppliedAt).AsQueryable();
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalElectricians = await _context.Electricians.CountAsync();
            ViewBag.TotalCompanies = await _context.Companies.CountAsync();
            ViewBag.TotalJobs = await _context.Jobs.CountAsync();
            ViewBag.TotalRevenue = (decimal)(await _context.Payments.Where(p => p.Status == PaymentStatus.Paid).Select(p => (double)p.Amount).SumAsync());
            ViewBag.PendingApplications = await _context.JobApplications.Where(ja => ja.Status == "Pending").CountAsync();
            ViewBag.TotalPagesUsers = Math.Ceiling((double)await _context.Users.CountAsync() / pageSize);
            ViewBag.TotalPagesElectricians = Math.Ceiling((double)await _context.Electricians.CountAsync() / pageSize);
            ViewBag.TotalPagesCompanies = Math.Ceiling((double)await _context.Companies.CountAsync() / pageSize);
            ViewBag.TotalPagesJobs = Math.Ceiling((double)await _context.Jobs.CountAsync() / pageSize);
            this.ApplyPaging(page, pageSize, ViewBag.TotalPagesUsers, ViewBag.TotalPagesElectricians, ViewBag.TotalPagesCompanies, ViewBag.TotalPagesJobs);
            // ensure page is in valid range
            if (page < 1) page = 1;
            if (page > (int)(ViewBag.TotalPagesUsers ?? 1)) page = 1;
            ViewBag.CurrentPage = page;
            var viewModel = new AdminDashboardViewModel
            {
                Users = await usersQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(),
                Electricians = await electriciansQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(),
                Companies = await companiesQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(),
                Jobs = await jobsQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(),
                // simplified revenue for paginated view
                TotalRevenue = (decimal)(await _context.Payments.Where(p => p.Status == PaymentStatus.Paid).Select(p => (double)p.Amount).SumAsync()),
                PendingApplications = await _context.JobApplications.Where(ja => ja.Status == "Pending").CountAsync()
            };
            return View("Index", viewModel);
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users
                .Include(u => u.ElectricianProfile)
                .Include(u => u.CompanyProfile)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
            return View("Users", users);
        }

        public async Task<IActionResult> Electricians()
        {
            var electricians = await _context.Electricians
                .Include(e => e.User)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
            return View("Electricians", electricians);
        }

        public async Task<IActionResult> Companies()
        {
            var companies = await _context.Companies
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
            return View("Companies", companies);
        }

        public async Task<IActionResult> Jobs()
        {
            var jobs = await _context.Jobs
                .Include(j => j.Company)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
            return View("Jobs", jobs);
        }

        public async Task<IActionResult> Subscriptions() // FIXED: Added this action
        {
            var subscriptions = await _context.Subscriptions
                .Include(s => s.User)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
            return View("Subscriptions", subscriptions);
        }

        public async Task<IActionResult> AIScans()
        {
            var scans = await _context.AIScans
                .Include(a => a.User)
                .OrderByDescending(a => a.CreatedAt)
                .Take(50)
                .ToListAsync();
            return View("AIScans", scans);
        }

        public async Task<IActionResult> Revenue()
        {
            var revenue = await _context.Payments
                .Where(p => p.Status == PaymentStatus.Paid)
                .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
                .Select(g => new MonthlyRevenue
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Amount = (decimal)g.Sum(p => (double)p.Amount)
                })
                .OrderByDescending(r => r.Year)
                .ThenByDescending(r => r.Month)
                .ToListAsync();
            return View("Revenue", revenue);
        }

        public async Task<IActionResult> Messages() // FIXED: Spelling
        {
            var messages = await _context.ContactMessages
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
            return View("Messages", messages);
        }

        public IActionResult Settings()
        {
            return View("Settings");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto model)
        {
            if (model == null) return Json(new { success = false, message = "Invalid data." });

            var user = await _context.Users.FindAsync(model.Id);
            if (user == null) return Json(new { success = false, message = "User not found." });

            if (!string.IsNullOrWhiteSpace(model.FullName)) user.FullName = model.FullName.Trim();
            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                var newEmail = model.Email.Trim().ToLowerInvariant();
                if (newEmail != user.Email && await _context.Users.AnyAsync(u => u.Email == newEmail))
                    return Json(new { success = false, message = "Email already in use." });
                user.Email = newEmail;
            }
            if (!string.IsNullOrWhiteSpace(model.Role) && Enum.TryParse<UserRole>(model.Role, true, out var parsedRole))
            {
                user.Role = parsedRole;
            }
            if (!string.IsNullOrWhiteSpace(model.Status))
                user.IsActive = model.Status.Equals("Active", StringComparison.OrdinalIgnoreCase);

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return Json(new { success = false, message = "User not found." });
            var currentId = int.TryParse(User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), out var cid) ? cid : 0;
            if (user.Id == currentId) return Json(new { success = false, message = "You cannot delete your own account." });
            if (user.Role == UserRole.Admin && await _context.Users.CountAsync(u => u.Role == UserRole.Admin) <= 1)
                return Json(new { success = false, message = "Cannot delete the last admin." });

            try
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                return Json(new { success = false, message = "Cannot delete user with related records." });
            }

            return Json(new { success = true });
        }

        public class UpdateUserDto
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
        }

        public class AdminDashboardViewModel
        {
            public int TotalUsers { get; set; }
            public int TotalElectricians { get; set; }
            public int TotalCompanies { get; set; }
            public int TotalJobs { get; set; }
            public decimal TotalRevenue { get; set; }
            public int PendingApplications { get; set; }
            public List<User> Users { get; set; } = new List<User>();
            public List<Electrician> Electricians { get; set; } = new List<Electrician>();
            public List<Company> Companies { get; set; } = new List<Company>();
            public List<Job> Jobs { get; set; } = new List<Job>();
        }

        public class MonthlyRevenue
        {
            public int Year { get; set; }
            public int Month { get; set; }
            public decimal Amount { get; set; }
        }

        // Paging helper
        private int? ApplyPaging(int page, int pageSize, params int?[] totalPages)
        {
            if (totalPages == null || totalPages.Length == 0) return null;
            int maxPages = totalPages.Max() ?? 1;
            ViewBag.TotalPages = maxPages;
            if (page < 1) page = 1;
            if (page > maxPages) page = maxPages;
            ViewBag.CurrentPage = page;
            return page;
        }
    }
}