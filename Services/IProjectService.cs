using Opdracht3_wpfw.Models;

namespace Opdracht3_wpfw.Services
{
    public interface IProjectService
    {
      
        Task<List<Project>> GetAllProjectsAsync();
        
        Task<Project?> GetProjectByIdAsync(int id);

        Task<Project> AddProjectAsync(Project project);

        Task<bool> UpdateProjectAsync(int id, Project project);

        Task<bool> DeleteProjectAsync(int id);


    
    }
}
