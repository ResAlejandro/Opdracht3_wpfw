using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Opdracht3_wpfw.Data;
using Opdracht3_wpfw.Models;

namespace Opdracht3_wpfw.Services
{
    public class ProjectService(AppDatabaseContext context) : IProjectService
    {


        //static List<Project> projects = new List<Project> {

        //    new Project { Id = 1, Title = "Quote Generator", Description = "Een generator die quotes uitleest", Category = "JavaScript", GitHubUrl = "https://github.com/EstailinAlejandro/Quote-generatorEA.github.io", Date = new DateTime(2022, 2, 11) },
        //         new Project { Id = 2, Title = "Challenge-EetMee-symfony", Description = "Een applicatie gemaakt voor het beheren van een Foodbox. Bedoelt als solutie van SDG 2 geen honger", Category = "Symfony", GitHubUrl = "https://github.com/EstailinAlejandro/Challenge-EetMee-symfony", Date = new DateTime(2026, 1, 20) },
        //          new Project { Id = 3, Title = "Holobox-info", Description = "Dit was een stage opdracht en de bedoeling was een app voor de holobox waarin je alle opleiding binnen ROC Mondriaan kon zien.", Category = "Symfony", GitHubUrl = "https://github.com/EstailinAlejandro/Holobox-info", Date = new DateTime(2023, 11, 9) },
        //           new Project { Id = 4, Title = "CONWAY-S-GAME-OF-LIFE", Description = "Conway’s Game of Life is een zogenaamde nul-speler-spel (cellular automaton), in 1970 bedacht door de Britse wiskundige John Horton Conway.", Category = "Java", GitHubUrl = "https://github.com/ResAlejandro/CONWAY-S-GAME-OF-LIFE", Date = new DateTime(2026, 6, 25) },
        //};



        public Task<Project> AddProjectAsync(Project project)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteProjectAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Project>> GetAllProjectsAsync()
           => await context.Projects.ToListAsync();
            
          
            
        

        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            var result = await context.Projects.FindAsync(id);
            return result;
        }

        public Task<bool> UpdateProjectAsync(int id, Project project)
        {
            throw new NotImplementedException();
        }
    }
}
