using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Opdracht3_wpfw.Models;

namespace Opdracht3_wpfw.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        [HttpGet]

       public async Task<ActionResult<List<Project>>> GetProjects () 
            => await Task.FromResult(Ok(Projects);
    }
}
