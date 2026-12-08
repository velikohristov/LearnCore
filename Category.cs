using System.ComponentModel.DataAnnotations;

namespace ProjectManagementSystem.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public ICollection<TaskItem> Tasks { get; set; }
            = new List<TaskItem>();
    }
}