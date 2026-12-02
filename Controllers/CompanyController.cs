using ElectroScanAI.Data;
using ElectroScanAI.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ElectroScanAI.Controllers
{
    [Authorize(Roles = "Company")]
    public class CompanyController : Controller
    {
        private readonly ElectroscannDbContext _context;
        public CompanyController(ElectroscannDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var company = await _context.Companies.Include(c => c.User).Include(c => c.Jobs).ThenInclude(j => j.JobApplications).FirstOrDefaultAsync(c => c.UserId == userId);
            if (company == null) return NotFound();
            return View(company);
        }

        public async Task<IActionResult> Profile()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var company = await _context.Companies.Include(c => c.User).FirstOrDefaultAsync(c => c.UserId == userId);
            if (company == null) return NotFound();
            return View(company);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(Company model)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var company = await _context.Companies.Include(c => c.User).FirstOrDefaultAsync(c => c.UserId == userId);
            if (company == null) return NotFound();
            company.CompanyName = model.CompanyName;
            company.Description = model.Description;
            company.Location = model.Location;
            if (company.User != null) company.User.FullName = model.CompanyName;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Company profile updated.";
            return RedirectToAction("Profile");
        }

        public async Task<IActionResult> Messages() => RedirectToAction("Inbox", "Messages");
    }
}
