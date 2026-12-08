using System.ComponentModel.DataAnnotations;

namespace ProjectManagementSystem.Models
{
    public class Priority
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string Name { get; set; } = string.Empty;

        public int Level { get; set; }

        public ICollection<TaskItem> Tasks { get; set; }
            = new List<TaskItem>();
    }
}