using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RealTimeNotification.Data;
using RealTimeNotification.Hubs;
using RealTimeNotification.Models;

namespace RealTimeNotification.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ApplicationDbContext _context;
        public HomeController(IHubContext<NotificationHub> hubContext, ApplicationDbContext context)
        {
            _hubContext = hubContext;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var notifications = await _context.Notifications
                                .OrderByDescending(n => n.CreatedAt)
                                .Take(10)
                                .ToListAsync();

            return View(notifications);

        }

        // Action to send notification (বাটন ক্লিকে কল হবে)
        [HttpPost]
        public async Task<IActionResult> SendNotification(string title, string message, string? userId)
        {
            // 1. Save to database (ডাটাবেসে সেভ করো)
            var notification = new Notification
            {
                Title = title,
                Message = message,
                UserId = userId,  // null = for everyone
                CreatedAt = DateTime.Now
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // 2. Send real-time (রিয়েল-টাইমে পাঠাও)
            if (string.IsNullOrEmpty(userId))
            {
                // Send to ALL (সবাইকে)
                await _hubContext.Clients.All
                    .SendAsync("ReceiveNotification", title, message, notification.Id);
            }
            else
            {
                // Send to specific user (নির্দিষ্ট ইউজারকে)
                await _hubContext.Clients.User(userId)
                    .SendAsync("ReceiveNotification", title, message, notification.Id);
            }

            return Json(new { success = true, id = notification.Id });
        }


        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification != null)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return Json(new { success = true });
        }

        public async Task<IActionResult> GetUnreadCount()
        {
            var count = await _context.Notifications
                .Where(n => !n.IsRead)
                .CountAsync();

            return Json(new { count });
        }


    }
}
