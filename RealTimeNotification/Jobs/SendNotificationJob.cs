using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Quartz;
using RealTimeNotification.Data;
using RealTimeNotification.Hubs;
using RealTimeNotification.Models;

namespace RealTimeNotification.Jobs
{
    // Quartz Job = Background worker
    // ব্যাকগ্রাউন্ডে কাজ করা লোক
    [DisallowConcurrentExecution] // Don't run same job twice at same time
    public class SendNotificationJob : IJob
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SendNotificationJob> _logger;

        public SendNotificationJob(
            IHubContext<NotificationHub> hubContext,
            ApplicationDbContext context,
            ILogger<SendNotificationJob> logger)
        {
            _hubContext = hubContext;
            _context = context;
            _logger = logger;
        }

        // This runs when job triggers (জব ট্রিগার হলে এটা চলে)
        public async Task Execute(IJobExecutionContext context)
        {
            // Get job ID from Quartz context
            var jobId = context.JobDetail.JobDataMap.GetInt("JobId");

            _logger.LogInformation($"🚀 Executing job #{jobId} at {DateTime.Now}");

            try
            {
                var job = await _context.NotificationJobs.FindAsync(jobId);
                if (job == null || job.Status == "completed")
                {
                    _logger.LogWarning($"Job #{jobId} not found or already done");
                    return;
                }

                // Mark as running
                job.Status = "running";
                await _context.SaveChangesAsync();

                // Get target users based on segment
                // কোন ইউজারদের পাঠাবো?
                List<string> targetUserIds;

                if (string.IsNullOrEmpty(job.TargetUserId))
                {
                    // Send to segment (ভিআইপি/রেগুলার/নিউ)
                    targetUserIds = await _context.Users
                        .Where(u => u.IsActive &&
                              (job.UserSegment == "all" || u.Segment == job.UserSegment))
                        .Select(u => u.UserId)
                        .ToListAsync();
                }
                else
                {
                    // Send to specific user (নির্দিষ্ট ইউজার)
                    targetUserIds = new List<string> { job.TargetUserId };
                }

                // Save notification to database for history
                foreach (var userId in targetUserIds)
                {
                    var notification = new Notification
                    {
                        Title = job.Title,
                        Message = job.Message,
                        UserId = userId,
                        Type = job.Type,
                        CreatedAt = DateTime.Now
                    };
                    _context.Notifications.Add(notification);
                }
                await _context.SaveChangesAsync();

                // Send real-time via SignalR
                if (string.IsNullOrEmpty(job.TargetUserId))
                {
                    // Send to ALL online users
                    await _hubContext.Clients.All.SendAsync(
                        "ReceiveNotification",
                        job.Title,
                        job.Message,
                        job.Type  // info, promotion, warning, alert
                    );
                }
                else
                {
                    // Send to specific user
                    await _hubContext.Clients.User(job.TargetUserId).SendAsync(
                        "ReceiveNotification",
                        job.Title,
                        job.Message,
                        job.Type
                    );
                }

                // Mark job as completed
                job.Status = "completed";
                job.ExecutedAt = DateTime.Now;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"✅ Job #{jobId} completed. Sent to {targetUserIds.Count} users");

                // If recurring, schedule next run
                if (job.IsRecurring && !string.IsNullOrEmpty(job.CronExpression))
                {
                    // Next run automatically handled by Quartz trigger
                    job.Status = "pending"; // Reset for next run
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Job #{jobId} failed");

                var job = await _context.NotificationJobs.FindAsync(jobId);
                if (job != null)
                {
                    job.Status = "failed";
                    job.ErrorMessage = ex.Message;
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}
