using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Opdracht3_wpfw.Data;
using Opdracht3_wpfw.Dtos;
using Opdracht3_wpfw.Models;

namespace Opdracht3_wpfw.Services
{
    public class ProjectService(AppDatabaseContext context) : IProjectService
    {

        public async Task<ProjectResponse> AddProjectAsync(CreateProjectRequest project)
        {
            var newProject = new Project
            {
                Title = project.Title,
                Description = project.Description,
                Category = project.Category,
                GitHubUrl = project.GitHubUrl,
                Date = project.Date,
            };

            context.Projects.Add(newProject);
            await context.SaveChangesAsync();

            return new ProjectResponse
            {
                Id = newProject.Id,
                Title = project.Title,
                Description = project.Description,
                Category = project.Category,
                GitHubUrl = project.GitHubUrl,
                Date = project.Date,
            };
        }

        public async Task<bool> DeleteProjectAsync(int id)
        {
            var existingProject = await context.Projects.FindAsync(id);
            if (existingProject is null)
                return false;

            context.Projects.Remove(existingProject);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProjectResponse>> GetAllProjectsAsync()
           => await context.Projects.Select(p => new ProjectResponse
           {
               Id = p.Id,
               Title = p.Title,
               Description = p.Description,
               Category = p.Category,
               GitHubUrl = p.GitHubUrl,
               Date = p.Date,
           }).ToListAsync();





        public async Task<ProjectResponse?> GetProjectByIdAsync(int id)
        {
            var result = await context.Projects
                .Where(p => p.Id == id)
                .Select(p => new ProjectResponse
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Category = p.Category,
                    GitHubUrl = p.GitHubUrl,
                    Date = p.Date,
                }).FirstOrDefaultAsync();

            return result;
        }

        public async Task<bool> UpdateProjectAsync(int id, UpdateProjectRequest project)
        {
            var existingProject = await context.Projects.FindAsync(id);
            if (existingProject is null)
            return false;
            

            existingProject.Title = project.Title;
            existingProject.Description = project.Description;
            existingProject.Category = project.Category;
            existingProject.GitHubUrl = project.GitHubUrl;
            existingProject.Date = project.Date;

            await context.SaveChangesAsync();
            return true;
        }


    }
}