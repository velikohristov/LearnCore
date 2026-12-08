using System.ComponentModel.DataAnnotations;

namespace ProjectManagementSystem.Models
{
    public class TaskComment
    {
        public int Id { get; set; }

        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        // Task relationship
        public int TaskItemId { get; set; }

        public TaskItem? TaskItem { get; set; }

        // User relationship
        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }
    }
}