using Microsoft.EntityFrameworkCore;
using ProjectManagementSystem.Data;
using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
        {
            return await _context.TaskItems
                .AsNoTracking()
                .Include(t => t.Project)
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .Include(t => t.AssignedUser)
                .ToListAsync();
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await _context.TaskItems
                .Include(t => t.Project)
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .Include(t => t.AssignedUser)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByProjectAsync(
            int projectId)
        {
            return await _context.TaskItems
                .AsNoTracking()
                .Where(t => t.ProjectId == projectId)
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByUserAsync(
            string userId)
        {
            return await _context.TaskItems
                .AsNoTracking()
                .Where(t => t.AssignedUserId == userId)
                .Include(t => t.Project)
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .ToListAsync();
        }

        public async Task<TaskItem> CreateTaskAsync(TaskItem task)
        {
            task.CreatedOn = DateTime.UtcNow;

            _context.TaskItems.Add(task);

            await _context.SaveChangesAsync();

            return task;
        }

        public async Task<bool> UpdateTaskAsync(TaskItem task)
        {
            var existingTask = await _context.TaskItems
                .FirstOrDefaultAsync(t => t.Id == task.Id);

            if (existingTask == null)
            {
                return false;
            }

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.DueDate = task.DueDate;
            existingTask.IsCompleted = task.IsCompleted;
            existingTask.ProjectId = task.ProjectId;
            existingTask.CategoryId = task.CategoryId;
            existingTask.PriorityId = task.PriorityId;
            existingTask.AssignedUserId = task.AssignedUserId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _context.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return false;
            }

            _context.TaskItems.Remove(task);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<TaskItem>> SearchTasksAsync(
            string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllTasksAsync();
            }

            searchTerm = searchTerm.Trim();

            return await _context.TaskItems
                .AsNoTracking()
                .Where(t =>
                    t.Title.Contains(searchTerm) ||
                    (t.Description != null &&
                     t.Description.Contains(searchTerm)))
                .Include(t => t.Project)
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .ToListAsync();
        }

        public async Task<bool> MarkTaskAsCompletedAsync(int id)
        {
            var task = await _context.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return false;
            }

            task.IsCompleted = true;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}