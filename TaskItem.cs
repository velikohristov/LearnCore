using System.ComponentModel.DataAnnotations;

namespace ProjectManagementSystem.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public DateTime? DueDate { get; set; }

        public bool IsCompleted { get; set; }

        // Project relationship
        public int ProjectId { get; set; }

        public Project? Project { get; set; }

        // Category relationship
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        // Priority relationship
        public int PriorityId { get; set; }

        public Priority? Priority { get; set; }

        // Assigned user relationship
        public string? AssignedUserId { get; set; }

        public ApplicationUser? AssignedUser { get; set; }

        public ICollection<TaskComment> Comments { get; set; }
            = new List<TaskComment>();
    }
}