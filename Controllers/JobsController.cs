using System.Security.Claims;
using Electroscann_ai.Data;
using Electroscann_ai.Models.ViewModels;
using ElectroScanAI.Models.Entities;
using ElectroScanAI.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Electroscann_ai.Controllers;

public class JobsController : Controller
{
    private readonly ElectroscannDbContext _db;

    public JobsController(ElectroscannDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q, string? category, string? type)
    {
        var query = _db.Jobs.Include(j => j.Company).AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = $"%{q.Trim()}%";
            query = query.Where(j =>
                EF.Functions.Like(j.Title, term) ||
                EF.Functions.Like(j.Location, term) ||
                EF.Functions.Like(j.Company.CompanyName, term));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(j => j.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(j => j.JobType == type);
        }

        var jobs = await query
            .OrderBy(j => j.Status == JobStatus.Open ? 0 : 1)
            .ThenByDescending(j => j.CreatedAt)
            .ToListAsync();

        var model = new JobIndexViewModel
        {
            Jobs = jobs,
            Search = q,
            Category = category,
            Type = type,
            Categories = await _db.Jobs.Select(j => j.Category).Distinct().OrderBy(c => c).ToListAsync(),
            TotalOpen = await _db.Jobs.CountAsync(j => j.Status == JobStatus.Open),
            CompanyCount = await _db.Companies.CountAsync()
        };

        var openJobs = jobs.Where(j => j.Status == JobStatus.Open).ToList();
        model.AverageBudget = openJobs.Count == 0 ? 0 : Math.Round(openJobs.Average(j => j.Budget), 0);

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var job = await _db.Jobs
            .Include(j => j.Company).ThenInclude(c => c.User)
            .Include(j => j.JobApplications).ThenInclude(a => a.Electrician).ThenInclude(e => e.User)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (job is null)
        {
            return NotFound();
        }

        if (User.Identity?.IsAuthenticated == true && User.IsInRole(nameof(UserRole.Electrician)))
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            ViewBag.HasApplied = job.JobApplications.Any(a => a.Electrician.UserId == userId);
        }

        ViewBag.RelatedJobs = await _db.Jobs
            .Include(j => j.Company)
            .Where(j => j.Id != id && j.Status == JobStatus.Open && j.Category == job.Category)
            .OrderByDescending(j => j.CreatedAt)
            .Take(3)
            .ToListAsync();

        return View(job);
    }

    [Authorize(Roles = nameof(UserRole.Electrician))]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(int id, string? coverLetter, decimal proposedRate)
    {
        var job = await _db.Jobs
            .Include(j => j.Company)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (job is null)
        {
            return NotFound();
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var electrician = await _db.Electricians.Include(e => e.User).FirstOrDefaultAsync(e => e.UserId == userId);

        if (electrician is null)
        {
            TempData["Error"] = "Complete your electrician profile before applying.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (job.Status != JobStatus.Open)
        {
            TempData["Error"] = "This job is no longer accepting applications.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (await _db.JobApplications.AnyAsync(a => a.JobId == id && a.ElectricianId == electrician.Id))
        {
            TempData["Info"] = "You have already applied to this job.";
            return RedirectToAction(nameof(Details), new { id });
        }

        _db.JobApplications.Add(new JobApplication
        {
            JobId = id,
            ElectricianId = electrician.Id,
            CoverLetter = coverLetter?.Trim(),
            ProposedRate = proposedRate > 0 ? proposedRate : job.Budget,
            Status = ApplicationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        });

        _db.Notifications.Add(new Notification
        {
            UserId = job.Company.UserId,
            Title = "New job application",
            Body = $"{electrician.User?.FullName ?? "An electrician"} applied to {job.Title}.",
            Type = "info",
            CreatedAt = DateTime.UtcNow
        });

        _db.ActivityLogs.Add(new ActivityLog
        {
            UserId = userId,
            Action = "Applied to job",
            Details = job.Title,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        });

        await _db.SaveChangesAsync();

        TempData["Success"] = "Application sent. The company can now review your profile.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
