using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItem>> GetAllTasksAsync();

        Task<TaskItem?> GetTaskByIdAsync(int id);

        Task<IEnumerable<TaskItem>> GetTasksByProjectAsync(int projectId);

        Task<IEnumerable<TaskItem>> GetTasksByUserAsync(string userId);

        Task<TaskItem> CreateTaskAsync(TaskItem task);

        Task<bool> UpdateTaskAsync(TaskItem task);

        Task<bool> DeleteTaskAsync(int id);

        Task<IEnumerable<TaskItem>> SearchTasksAsync(string searchTerm);

        Task<bool> MarkTaskAsCompletedAsync(int id);
    }
}