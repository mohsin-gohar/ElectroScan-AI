using ElectroScanAI.Data;
using ElectroScanAI.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ElectroScanAI.Controllers
{
    [Authorize(Roles = "Client")]
    public class ClientController : Controller
    {
        private readonly ElectroscannDbContext _context;
        public ClientController(ElectroscannDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();
            ViewBag.Scans = await _context.AIScans.Where(s => s.UserId == userId).OrderByDescending(s => s.CreatedAt).Take(5).ToListAsync();
            ViewBag.Payments = await _context.Payments.Where(p => p.UserId == userId).OrderByDescending(p => p.PaymentDate).Take(5).ToListAsync();
            ViewBag.Notifications = await _context.Notifications.Where(n => n.UserId == userId && !n.IsRead).CountAsync();
            return View(user);
        }

        public IActionResult BookService() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> BookService(string service, string details, string address)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            _context.Notifications.Add(new Notification { UserId = userId, Title = "Service booked", Body = $"{service} requested at {address}", Type = "Service" });
            _context.ActivityLogs.Add(new ActivityLog { UserId = userId, Action = "BookService", Details = service });
            await _context.SaveChangesAsync();
            TempData["Success"] = "Service request submitted.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MyRequests()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var logs = await _context.ActivityLogs.Where(a => a.UserId == userId).OrderByDescending(a => a.CreatedAt).ToListAsync();
            return View(logs);
        }

        public async Task<IActionResult> Payments()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var payments = await _context.Payments.Where(p => p.UserId == userId).OrderByDescending(p => p.PaymentDate).ToListAsync();
            return View(payments);
        }

        public async Task<IActionResult> Messages() => RedirectToAction("Inbox", "Messages");
    }
}
