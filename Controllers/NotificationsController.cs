using ElectroScanAI.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ElectroScanAI.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly ElectroscannDbContext _context;
        public NotificationsController(ElectroscannDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var notes = await _context.Notifications.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToListAsync();
            return View(notes);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(int id)
        {
            var note = await _context.Notifications.FindAsync(id);
            if (note != null) { note.IsRead = true; await _context.SaveChangesAsync(); }
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var notes = await _context.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
            foreach (var n in notes) n.IsRead = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
