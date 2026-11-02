using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Opdracht3_wpfw.Models;
using Opdracht3_wpfw.Services;

namespace Opdracht3_wpfw.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController(IProjectService service) : ControllerBase
    {
        // Alle projecten ophalen
        [HttpGet]
        public async Task<ActionResult<List<Project>>> GetProjects()
            => Ok(await service.GetAllProjectsAsync());

        // 1 project ophalen op basis van id
        [HttpGet("{id}")]
        public async Task <ActionResult<Project>> GetProject(int id)
        {
            var projects = await service.GetProjectByIdAsync(id);
            if (projects is null)
            {
                return null;
            }
            return Ok(projects);
        }

           
    }
}
