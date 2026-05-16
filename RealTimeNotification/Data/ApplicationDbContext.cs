using Microsoft.EntityFrameworkCore;
using RealTimeNotification.Models;

namespace RealTimeNotification.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Notifications table (নোটিফিকেশন টেবিল)
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationJob> NotificationJobs { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
