using Microsoft.EntityFrameworkCore;
using ProjectManagementSystem.Data;
using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.Services
{
    public class ProjectService : IProjectService
    {
        private readonly ApplicationDbContext _context;

        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all projects
        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            return await _context.Projects
                .AsNoTracking()
                .Include(p => p.Owner)
                .ToListAsync();
        }

        // Get project by ID
        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Get projects owned by a specific user
        public async Task<IEnumerable<Project>> GetProjectsByUserAsync(
            string userId)
        {
            return await _context.Projects
                .AsNoTracking()
                .Where(p => p.OwnerId == userId)
                .ToListAsync();
        }

        // Create a new project
        public async Task<Project> CreateProjectAsync(Project project)
        {
            project.CreatedOn = DateTime.UtcNow;

            _context.Projects.Add(project);

            await _context.SaveChangesAsync();

            return project;
        }

        // Update an existing project
        public async Task<bool> UpdateProjectAsync(Project project)
        {
            var existingProject = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == project.Id);

            if (existingProject == null)
            {
                return false;
            }

            existingProject.Name = project.Name;
            existingProject.Description = project.Description;
            existingProject.Deadline = project.Deadline;
            existingProject.IsCompleted = project.IsCompleted;

            await _context.SaveChangesAsync();

            return true;
        }

        // Delete a project
        public async Task<bool> DeleteProjectAsync(int id)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
            {
                return false;
            }

            _context.Projects.Remove(project);

            await _context.SaveChangesAsync();

            return true;
        }

        // Search projects
        public async Task<IEnumerable<Project>> SearchProjectsAsync(
            string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllProjectsAsync();
            }

            searchTerm = searchTerm.Trim();

            return await _context.Projects
                .AsNoTracking()
                .Where(p =>
                    p.Name.Contains(searchTerm) ||
                    (p.Description != null &&
                     p.Description.Contains(searchTerm)))
                .ToListAsync();
        }
    }
}