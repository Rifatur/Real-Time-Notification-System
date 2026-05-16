using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RealTimeNotification.Data;
using RealTimeNotification.Hubs;
using RealTimeNotification.Models;
using RealTimeNotification.Services;

namespace RealTimeNotification.Controllers
{
    public class NotificationController : Controller
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ApplicationDbContext _context;
        private readonly QuartzJobService _jobService;

        public NotificationController(
            IHubContext<NotificationHub> hubContext,
            ApplicationDbContext context,
            QuartzJobService jobService)
        {
            _hubContext = hubContext;
            _context = context;
            _jobService = jobService;
        }

        // Dashboard view 
        public IActionResult Dashboard()
        {
            return View();
        }

        // Send immediately 
        [HttpPost]
        public async Task<IActionResult> SendNow(string title, string message, string type, string? userId, string segment)
        {
            // Save to notification history
            var notification = new Notification
            {
                Title = title,
                Message = message,
                Type = type,
                UserId = userId,
                CreatedAt = DateTime.Now
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Send via SignalR
            if (string.IsNullOrEmpty(userId))
            {
                // Send to segment or all
                var targetUsers = await _context.Users
                    .Where(u => u.IsActive && (segment == "all" || u.Segment == segment))
                    .Select(u => u.UserId)
                    .ToListAsync();

                foreach (var uid in targetUsers)
                {
                    await _hubContext.Clients.User(uid)
                        .SendAsync("ReceiveNotification", title, message, type);
                }
            }
            else
            {
                await _hubContext.Clients.User(userId)
                    .SendAsync("ReceiveNotification", title, message, type);
            }

            return Json(new { success = true, sentAt = DateTime.Now });
        }

        //  Schedule for later 
        [HttpPost]
        public async Task<IActionResult> Schedule(
            string title,
            string message,
            string type,
            string? userId,
            string segment,
            DateTime scheduledTime,
            bool isRecurring,
            string? cronExpression)
        {
            // Save job to database
            var job = new NotificationJob
            {
                Title = title,
                Message = message,
                Type = type,
                TargetUserId = userId,
                UserSegment = segment,
                ScheduledTime = scheduledTime,
                IsRecurring = isRecurring,
                CronExpression = isRecurring ? cronExpression : null,
                Status = "pending",
                CreatedAt = DateTime.Now
            };

            _context.NotificationJobs.Add(job);
            await _context.SaveChangesAsync();

            // Schedule with Quartz
            if (isRecurring && !string.IsNullOrEmpty(cronExpression))
            {
                await _jobService.ScheduleRecurringAsync(job.Id, cronExpression);
            }
            else
            {
                await _jobService.ScheduleNotificationAsync(job.Id, scheduledTime);
            }

            return Json(new
            {
                success = true,
                jobId = job.Id,
                scheduledFor = scheduledTime,
                isRecurring
            });
        }

        //  Cancel scheduled job (বাতিল করো)
        [HttpPost]
        public async Task<IActionResult> CancelJob(int jobId)
        {
            await _jobService.CancelJobAsync(jobId);
            return Json(new { success = true });
        }

        // Get all jobs 
        [HttpGet]
        public async Task<IActionResult> GetJobs()
        {
            var jobs = await _context.NotificationJobs
                .OrderByDescending(j => j.CreatedAt)
                .Select(j => new
                {
                    j.Id,
                    j.Title,
                    j.Message,
                    j.Type,
                    j.ScheduledTime,
                    j.Status,
                    j.IsRecurring,
                    j.ExecutedAt,
                    j.UserSegment
                })
                .ToListAsync();

            return Json(jobs);
        }

        //  Get job statistics 
        [HttpGet]
        public async Task<IActionResult> GetStats()
        {
            var total = await _context.NotificationJobs.CountAsync();
            var pending = await _context.NotificationJobs.CountAsync(j => j.Status == "pending");
            var completed = await _context.NotificationJobs.CountAsync(j => j.Status == "completed");
            var failed = await _context.NotificationJobs.CountAsync(j => j.Status == "failed");

            var todaySent = await _context.Notifications
                .CountAsync(n => n.CreatedAt.Date == DateTime.Today);

            return Json(new { total, pending, completed, failed, todaySent });
        }

        //  Get notification history 
        [HttpGet]
        public async Task<IActionResult> GetHistory(string? userId, string? type)
        {
            var query = _context.Notifications.AsQueryable();

            if (!string.IsNullOrEmpty(userId))
                query = query.Where(n => n.UserId == userId);

            if (!string.IsNullOrEmpty(type))
                query = query.Where(n => n.Type == type);

            var history = await query
                .OrderByDescending(n => n.CreatedAt)
                .Take(100)
                .ToListAsync();

            return Json(history);
        }
    }
}