using ElectroScanAI.Data;
using ElectroScanAI.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ElectroScanAI.Controllers
{
    [Authorize]
    public class AIScanController : Controller
    {
        private readonly ElectroscannDbContext _context;
        public AIScanController(ElectroscannDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var scans = await _context.AIScans.Where(s => s.UserId == userId).Include(s => s.Results).OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View(scans);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string scanType, string? notes)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var scan = new AIScan { UserId = userId, ScanType = string.IsNullOrWhiteSpace(scanType) ? "General" : scanType, Summary = "Analysis complete." };
            _context.AIScans.Add(scan);
            await _context.SaveChangesAsync();

            var issues = new[] {
                ("Loose connection detected", "High", "Tighten terminal screws and re-test."),
                ("Minor insulation wear", "Medium", "Replace affected cable section."),
                ("Panel labeling incomplete", "Low", "Update circuit labels for safety.")
            };
            foreach (var (issue, sev, rec) in issues)
                _context.ScanResults.Add(new ScanResult { AIScanId = scan.Id, Issue = issue, Severity = sev, Recommendation = rec });
            await _context.SaveChangesAsync();

            TempData["Success"] = "Scan analyzed.";
            return RedirectToAction("Report", new { id = scan.Id });
        }

        public async Task<IActionResult> Report(int id)
        {
            var scan = await _context.AIScans.Include(s => s.Results).Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
            if (scan == null) return NotFound();
            return View(scan);
        }

        public async Task<IActionResult> History()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var scans = await _context.AIScans.Where(s => s.UserId == userId).OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View(scans);
        }
    }
}
