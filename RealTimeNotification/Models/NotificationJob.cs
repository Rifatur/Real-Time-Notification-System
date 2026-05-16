using System.ComponentModel.DataAnnotations;

namespace RealTimeNotification.Models
{
    public class NotificationJob
    {
        [Key]
        public int Id { get; set; }

        // What to send? (কী পাঠাবেন?)
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        // Who to send? (কাকে পাঠাবেন?)
        public string? TargetUserId { get; set; }  // null = all users
        public string UserSegment { get; set; } = "all"; // all, vip, regular, new

        // When to send? (কখন পাঠাবেন?)
        public DateTime ScheduledTime { get; set; }
        public bool IsRecurring { get; set; } = false;
        public string? CronExpression { get; set; }  // For recurring: "0 9 * * *" = daily 9am

        // What type? (কী ধরনের?)
        public string Type { get; set; } = "info"; // info, warning, promotion, alert

        // Job status (কাজের অবস্থা)
        public string Status { get; set; } = "pending"; // pending, running, completed, failed
        public DateTime? ExecutedAt { get; set; }
        public string? ErrorMessage { get; set; }

        // Created info (তৈরির তথ্য)
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; } = "system";
    }
}
