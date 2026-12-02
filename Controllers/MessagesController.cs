using ElectroScanAI.Data;
using ElectroScanAI.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ElectroScanAI.Controllers
{
    [Authorize]
    public class MessagesController : Controller
    {
        private readonly ElectroscannDbContext _context;
        public MessagesController(ElectroscannDbContext context) { _context = context; }

        public async Task<IActionResult> Inbox()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var messages = await _context.Messages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .Include(m => m.Sender).Include(m => m.Receiver)
                .OrderByDescending(m => m.SentAt).ToListAsync();

            var conversations = messages
                .GroupBy(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Select(g => g.OrderByDescending(m => m.SentAt).First())
                .ToList();
            ViewBag.Me = userId;
            return View(conversations);
        }

        public async Task<IActionResult> Conversation(int userId)
        {
            var me = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var other = await _context.Users.FindAsync(userId);
            if (other == null) return NotFound();
            var messages = await _context.Messages
                .Where(m => (m.SenderId == me && m.ReceiverId == userId) || (m.SenderId == userId && m.ReceiverId == me))
                .OrderBy(m => m.SentAt).ToListAsync();
            foreach (var m in messages.Where(m => m.ReceiverId == me && !m.IsRead)) m.IsRead = true;
            await _context.SaveChangesAsync();
            ViewBag.Other = other;
            ViewBag.Me = me;
            return View(messages);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(int receiverId, string content)
        {
            var me = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (string.IsNullOrWhiteSpace(content)) { TempData["Error"] = "Message cannot be empty."; return RedirectToAction("Conversation", new { userId = receiverId }); }
            _context.Messages.Add(new Message { SenderId = me, ReceiverId = receiverId, Content = content.Trim() });
            await _context.SaveChangesAsync();
            return RedirectToAction("Conversation", new { userId = receiverId });
        }

        public async Task<IActionResult> New()
        {
            var users = await _context.Users.Where(u => u.IsActive).OrderBy(u => u.FullName).ToListAsync();
            return View(users);
        }
    }
}
