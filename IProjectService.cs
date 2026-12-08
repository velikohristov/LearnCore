using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.Services
{
    public interface IProjectService
    {
        // Get all projects
        Task<IEnumerable<Project>> GetAllProjectsAsync();

        // Get project by ID
        Task<Project?> GetProjectByIdAsync(int id);

        // Get projects owned by a specific user
        Task<IEnumerable<Project>> GetProjectsByUserAsync(string userId);

        // Create a new project
        Task<Project> CreateProjectAsync(Project project);

        // Update an existing project
        Task<bool> UpdateProjectAsync(Project project);

        // Delete a project
        Task<bool> DeleteProjectAsync(int id);

        // Search projects
        Task<IEnumerable<Project>> SearchProjectsAsync(string searchTerm);
    }
}