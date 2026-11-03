using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Opdracht3_wpfw.Dtos;
using Opdracht3_wpfw.Models;
using Opdracht3_wpfw.Services;
using System.Formats.Asn1;

namespace Opdracht3_wpfw.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController(IProjectService service) : ControllerBase
    {
        // Alle projecten ophalen
        [HttpGet("GetAll")]
        public async Task<ActionResult<List<ProjectResponse>>> GetProjects()
            => Ok(await service.GetAllProjectsAsync());

        // 1 project ophalen op basis van id
        [HttpGet("Get/{id}")]
        public async Task<ActionResult<ProjectResponse>> GetProject(int id)
        {
            var projects = await service.GetProjectByIdAsync(id);
            if (projects is null)
            {
                return NotFound("Project met de bijhorende id is niet gevonden");
            }
            return Ok(projects);
        }

        //Project aanmaken
        [HttpPost("Add")]
        public async Task<ActionResult<ProjectResponse>> AddProject(CreateProjectRequest project)
        {
            var createdProject = await service.AddProjectAsync(project);
            return CreatedAtAction(nameof(GetProject), new { id = createdProject.Id }, createdProject);
        }

        //Een project updaten
        [HttpPut("Update/{id}")]
        public async Task<ActionResult> UpdateProject(int id, UpdateProjectRequest project)
        {
            var updated = await service.UpdateProjectAsync(id, project);
            return updated ? NoContent() : NotFound("Project met de bijhorende id is niet gevonden");
        }

        //Een project verwijderen
        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> DeleteProject(int id)
        {
            var deleted = await service.DeleteProjectAsync(id);
            return deleted ? NoContent() : NotFound("Project met de bijhorende id is niet gevonden");
        }



    }
}
