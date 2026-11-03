using Opdracht3_wpfw.Dtos;
using Opdracht3_wpfw.Models;

namespace Opdracht3_wpfw.Services
{
    public interface IProjectService
    {
      
        Task<List<ProjectResponse>> GetAllProjectsAsync();
        
        Task<ProjectResponse?> GetProjectByIdAsync(int id);

        Task<ProjectResponse> AddProjectAsync(CreateProjectRequest project);

        Task<bool> UpdateProjectAsync(int id, UpdateProjectRequest project);

        Task<bool> DeleteProjectAsync(int id);


    
    }
}
