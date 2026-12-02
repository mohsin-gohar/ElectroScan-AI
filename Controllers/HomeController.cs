using ElectroScanAI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElectroScanAI.Models.Entities;

namespace ElectroScanAI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ElectroscannDbContext _context;
        public HomeController(ElectroscannDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalJobs = await _context.Jobs.CountAsync();
            ViewBag.TotalElectricians = await _context.Electricians.CountAsync();
            ViewBag.RecentJobs = await _context.Jobs.Include(j => j.Company).OrderByDescending(j => j.CreatedAt).Take(6).ToListAsync();
            return View();
        }

        public IActionResult Services() => View();
        public IActionResult Pricing() => View();
        public IActionResult AIScanner() => View();
        public IActionResult Calculator() => View();
        public IActionResult Contact() => View();
        public IActionResult FAQ() => View();
        public IActionResult About() => View();
        public IActionResult Privacy() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(string name, string email, string subject, string message)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
            {
                TempData["Error"] = "Please fill all required fields.";
                return View();
            }
            _context.ContactMessages.Add(new Models.Entities.ContactMessage { Name = name.Trim(), Email = email.Trim(), Subject = subject, Message = message.Trim() });
            await _context.SaveChangesAsync();
            TempData["Success"] = "Thanks! We'll get back to you shortly.";
            return RedirectToAction("Contact");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View("Error");
    }
}
