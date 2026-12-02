using ElectroScanAI.Data;
using ElectroScanAI.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ElectroScanAI.Controllers
{
    [Authorize]
    public class JobsController : Controller
    {
        private readonly ElectroscannDbContext _context;
        public JobsController(ElectroscannDbContext context) { _context = context; }

        public async Task<IActionResult> Index(string? q, string? location)
        {
            var query = _context.Jobs.Include(j => j.Company).ThenInclude(c => c!.User).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(j => j.Title.Contains(q) || j.Description.Contains(q));
            if (!string.IsNullOrWhiteSpace(location)) query = query.Where(j => j.Location != null && j.Location.Contains(location));
            var jobs = await query.OrderByDescending(j => j.CreatedAt).ToListAsync();
            ViewBag.Query = q; ViewBag.Location = location;
            return View(jobs);
        }

        public async Task<IActionResult> Details(int id)
        {
            var job = await _context.Jobs.Include(j => j.Company).ThenInclude(c => c!.User).Include(j => j.JobApplications).ThenInclude(a => a.Electrician).ThenInclude(e => e!.User).FirstOrDefaultAsync(j => j.Id == id);
            if (job == null) return NotFound();
            return View(job);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Electrician")]
        public async Task<IActionResult> Apply(int jobId, string? coverLetter)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var electrician = await _context.Electricians.FirstOrDefaultAsync(e => e.UserId == userId);
            if (electrician == null) return BadRequest();

            var exists = await _context.JobApplications.AnyAsync(a => a.JobId == jobId && a.ElectricianId == electrician.Id);
            if (exists) { TempData["Error"] = "You already applied to this job."; return RedirectToAction("Details", new { id = jobId }); }

            _context.JobApplications.Add(new JobApplication { JobId = jobId, ElectricianId = electrician.Id, CoverLetter = coverLetter });
            await _context.SaveChangesAsync();
            TempData["Success"] = "Application submitted.";
            return RedirectToAction("Details", new { id = jobId });
        }

        [Authorize(Roles = "Company")]
        public async Task<IActionResult> MyJobs()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
            if (company == null) return NotFound();
            var jobs = await _context.Jobs.Where(j => j.CompanyId == company.Id).Include(j => j.JobApplications).OrderByDescending(j => j.CreatedAt).ToListAsync();
            return View(jobs);
        }

        [Authorize(Roles = "Company"), HttpGet]
        public IActionResult Create() => View(new Job());

        [HttpPost, Authorize(Roles = "Company"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Job model)
        {
            if (!ModelState.IsValid) return View(model);
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
            if (company == null) return BadRequest();
            model.CompanyId = company.Id;
            model.CreatedAt = DateTime.UtcNow;
            model.Status = "Open";
            _context.Jobs.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Job posted.";
            return RedirectToAction("MyJobs");
        }

        [Authorize(Roles = "Company")]
        public async Task<IActionResult> Applicants(int id)
        {
            var job = await _context.Jobs.Include(j => j.JobApplications).ThenInclude(a => a.Electrician).ThenInclude(e => e!.User).FirstOrDefaultAsync(j => j.Id == id);
            if (job == null) return NotFound();
            return View(job);
        }

        [HttpPost, Authorize(Roles = "Company"), ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateApplicationStatus(int applicationId, string status)
        {
            var app = await _context.JobApplications.FindAsync(applicationId);
            if (app == null) return NotFound();
            app.Status = status;
            await _context.SaveChangesAsync();
            return RedirectToAction("Applicants", new { id = app.JobId });
        }
    }
}
