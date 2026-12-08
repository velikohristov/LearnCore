using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.Services
{
    public interface ITaskCommentService
    {
        Task<IEnumerable<TaskComment>> GetCommentsByTaskAsync(int taskId);

        Task<TaskComment?> GetCommentByIdAsync(int id);

        Task<TaskComment> CreateCommentAsync(TaskComment comment);

        Task<bool> DeleteCommentAsync(int id);
    }
}