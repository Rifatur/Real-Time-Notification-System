using System.ComponentModel.DataAnnotations;

namespace RealTimeNotification.Models
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;
        public string? UserId { get; set; }

        // Is it read? 
        public bool IsRead { get; set; } = false;

        // When created? 
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Type: info, success, warning, danger
        public string Type { get; set; } = "info";
    }
}
