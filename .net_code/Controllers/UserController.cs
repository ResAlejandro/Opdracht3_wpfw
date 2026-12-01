using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Opdracht3_wpfw.Models;
using Opdracht3_wpfw.Policy;

namespace Opdracht3_wpfw.Controllers
{
    [Authorize(Policy = AppPolicies.ManageUsers)]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<User> _userManager;

        public UsersController(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        [HttpPut("{username}/edit-role")]
        public async Task<IActionResult> MakeEditor(string username)
        {
          var user = await _userManager.FindByNameAsync(username);
          if (user == null)
             return NotFound("Gebruiker niet gevonden");

          if (await _userManager.IsInRoleAsync(user, "Admin"))
             return BadRequest("Een Admin hoeft geen Editor te worden");

          if (await _userManager.IsInRoleAsync(user, "Editor"))
             return BadRequest("Gebruiker is al Editor");

          var result = await _userManager.AddToRoleAsync(user, "Editor");
          if (!result.Succeeded)
             return StatusCode(500, result.Errors);

                // Optioneel: Gast weghalen, zodat de gebruiker alleen Editor is
          if (await _userManager.IsInRoleAsync(user, "Gast"))
             await _userManager.RemoveFromRoleAsync(user, "Gast");

          var roles = await _userManager.GetRolesAsync(user);
          return Ok(new { username = user.UserName, roles });
   
        }
    }
}