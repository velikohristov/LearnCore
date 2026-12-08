using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ProjectManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        public DateTime RegisteredOn { get; set; } = DateTime.UtcNow;

        public ICollection<Project> Projects { get; set; }
            = new List<Project>();

        public ICollection<TaskItem> AssignedTasks { get; set; }
            = new List<TaskItem>();
    }
}