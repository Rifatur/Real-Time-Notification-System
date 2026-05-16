using System.ComponentModel.DataAnnotations;

namespace RealTimeNotification.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // User segment for targeted promotions
        // কোন ধরনের ইউজার?
        public string Segment { get; set; } = "regular"; // vip, regular, new
        public bool IsActive { get; set; } = true;
    }
}
