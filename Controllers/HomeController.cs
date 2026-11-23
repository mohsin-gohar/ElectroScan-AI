using Electroscann_ai.Data;
using Electroscann_ai.Models.ViewModels;
using ElectroScanAI.Models.Entities;
using ElectroScanAI.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Electroscann_ai.Controllers;

public class HomeController : Controller
{
    private readonly ElectroscannDbContext _db;

    public HomeController(ElectroscannDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.VerifiedElectricians = await _db.Electricians.CountAsync(e => e.IsVerified);
        ViewBag.OpenJobs = await _db.Jobs.CountAsync(j => j.Status == JobStatus.Open);
        ViewBag.CompletedScans = await _db.AIScans.CountAsync(s => s.Status == ScanStatus.Completed);
        ViewBag.Companies = await _db.Companies.CountAsync();

        ViewBag.FeaturedJobs = await _db.Jobs
            .Include(j => j.Company)
            .Where(j => j.Status == JobStatus.Open)
            .OrderByDescending(j => j.CreatedAt)
            .Take(3)
            .ToListAsync();

        ViewBag.TopElectricians = await _db.Electricians
            .Include(e => e.User)
            .OrderByDescending(e => e.Rating)
            .ThenByDescending(e => e.TotalJobsCompleted)
            .Take(3)
            .ToListAsync();

        return View();
    }

    public IActionResult Services() => View();

    public IActionResult Pricing() => View();

    public IActionResult Faq() => View();

    [HttpGet]
    public IActionResult Contact() => View(new ContactViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _db.ContactMessages.Add(new ContactMessage
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim().ToLowerInvariant(),
            Phone = model.Phone?.Trim(),
            Subject = model.Subject.Trim(),
            MessageBody = model.Message.Trim(),
            CreatedAt = DateTime.UtcNow
        });

        var adminId = await _db.Users
            .Where(u => u.Role == UserRole.Admin)
            .Select(u => (int?)u.Id)
            .FirstOrDefaultAsync();

        if (adminId.HasValue)
        {
            _db.Notifications.Add(new Notification
            {
                UserId = adminId.Value,
                Title = "New contact enquiry",
                Body = $"{model.Name}: {model.Subject}",
                Type = "info",
                CreatedAt = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync();

        TempData["Success"] = "Thanks — your message is with our team. We reply within one business day.";
        return RedirectToAction(nameof(Contact));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? id)
    {
        var code = id ?? 500;
        ViewBag.Code = code;
        ViewBag.Message = code switch
        {
            400 => "That request could not be processed.",
            401 => "Please sign in to continue.",
            403 => "You do not have access to this page.",
            404 => "We could not find the page you were looking for.",
            500 => "Something went wrong on our side.",
            _ => "An unexpected error occurred."
        };
        return View();
    }
}
