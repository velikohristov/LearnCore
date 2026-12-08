using Microsoft.EntityFrameworkCore;
using ProjectManagementSystem.Data;
using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.Services
{
    public class TaskCommentService : ITaskCommentService
    {
        private readonly ApplicationDbContext _context;

        public TaskCommentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskComment>> GetCommentsByTaskAsync(
            int taskId)
        {
            return await _context.TaskComments
                .AsNoTracking()
                .Include(c => c.User)
                .Where(c => c.TaskItemId == taskId)
                .OrderByDescending(c => c.CreatedOn)
                .ToListAsync();
        }

        public async Task<TaskComment?> GetCommentByIdAsync(int id)
        {
            return await _context.TaskComments
                .Include(c => c.User)
                .Include(c => c.TaskItem)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<TaskComment> CreateCommentAsync(
            TaskComment comment)
        {
            comment.CreatedOn = DateTime.UtcNow;

            _context.TaskComments.Add(comment);

            await _context.SaveChangesAsync();

            return comment;
        }

        public async Task<bool> DeleteCommentAsync(int id)
        {
            var comment = await _context.TaskComments
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
            {
                return false;
            }

            _context.TaskComments.Remove(comment);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}