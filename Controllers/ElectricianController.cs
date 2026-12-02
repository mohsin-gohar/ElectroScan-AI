using ElectroScanAI.Data;
using ElectroScanAI.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ElectroScanAI.Controllers
{
    [Authorize(Roles = "Electrician")]
    public class ElectricianController : Controller
    {
        private readonly ElectroscannDbContext _context;
        public ElectricianController(ElectroscannDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var electrician = await _context.Electricians.Include(e => e.User).Include(e => e.JobApplications).ThenInclude(a => a.Job).ThenInclude(j => j!.Company).FirstOrDefaultAsync(e => e.UserId == userId);
            if (electrician == null) return NotFound();
            ViewBag.Reviews = await _context.Reviews.Where(r => r.ElectricianId == electrician.Id).Include(r => r.Reviewer).OrderByDescending(r => r.CreatedAt).Take(5).ToListAsync();
            return View(electrician);
        }

        public async Task<IActionResult> Profile()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var electrician = await _context.Electricians.Include(e => e.User).FirstOrDefaultAsync(e => e.UserId == userId);
            if (electrician == null) return NotFound();
            return View(electrician);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(Electrician model)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var electrician = await _context.Electricians.Include(e => e.User).FirstOrDefaultAsync(e => e.UserId == userId);
            if (electrician == null) return NotFound();
            electrician.Bio = model.Bio;
            electrician.LicenseNumber = model.LicenseNumber;
            electrician.ExperienceYears = model.ExperienceYears;
            if (electrician.User != null) electrician.User.FullName = model.User?.FullName ?? electrician.User.FullName;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Profile updated.";
            return RedirectToAction("Profile");
        }

        public async Task<IActionResult> Applications()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var electrician = await _context.Electricians.FirstOrDefaultAsync(e => e.UserId == userId);
            if (electrician == null) return NotFound();
            var apps = await _context.JobApplications.Where(a => a.ElectricianId == electrician.Id).Include(a => a.Job).ThenInclude(j => j!.Company).OrderByDescending(a => a.AppliedAt).ToListAsync();
            return View(apps);
        }

        public async Task<IActionResult> Notifications() => await Task.FromResult(RedirectToAction("Index", "Notifications"));
    }
}
