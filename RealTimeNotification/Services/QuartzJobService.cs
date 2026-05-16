using Quartz;
using RealTimeNotification.Data;
using RealTimeNotification.Jobs;

namespace RealTimeNotification.Services
{
    public class QuartzJobService
    {
        private readonly IScheduler _scheduler;
        private readonly ApplicationDbContext _context;

        public QuartzJobService(IScheduler scheduler, ApplicationDbContext context)
        {
            _scheduler = scheduler;
            _context = context;
        }

        //  Schedule one-time job
        public async Task ScheduleNotificationAsync(int jobId, DateTime scheduledTime)
        {
            var jobKey = new JobKey($"NotificationJob_{jobId}", "notifications");

            // Create job
            var job = JobBuilder.Create<SendNotificationJob>()
                .WithIdentity(jobKey)
                .UsingJobData("JobId", jobId)
                .Build();

            // Create trigger at specific time
            var trigger = TriggerBuilder.Create()
                .WithIdentity($"Trigger_{jobId}", "notifications")
                .StartAt(DateTimeOffset.Parse(scheduledTime.ToString("yyyy-MM-ddTHH:mm:ss")))
                .Build();

            await _scheduler.ScheduleJob(job, trigger);
        }

        //  Schedule recurring job 
        public async Task ScheduleRecurringAsync(int jobId, string cronExpression)
        {
            var jobKey = new JobKey($"NotificationJob_{jobId}", "notifications");

            var job = JobBuilder.Create<SendNotificationJob>()
                .WithIdentity(jobKey)
                .UsingJobData("JobId", jobId)
                .Build();

            // Cron trigger: "0 9 * * *" = Every day at 9:00 AM
            var trigger = TriggerBuilder.Create()
                .WithIdentity($"Trigger_{jobId}", "notifications")
                .WithCronSchedule(cronExpression)
                .Build();

            await _scheduler.ScheduleJob(job, trigger);
        }

        // Cancel/Delete job
        public async Task CancelJobAsync(int jobId)
        {
            var jobKey = new JobKey($"NotificationJob_{jobId}", "notifications");
            await _scheduler.DeleteJob(jobKey);

            var job = await _context.NotificationJobs.FindAsync(jobId);
            if (job != null)
            {
                job.Status = "cancelled";
                await _context.SaveChangesAsync();
            }
        }

        // Reschedule job
        public async Task RescheduleAsync(int jobId, DateTime newTime)
        {
            await CancelJobAsync(jobId);
            await ScheduleNotificationAsync(jobId, newTime);
        }
    }
}
