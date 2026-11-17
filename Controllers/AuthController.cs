using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Opdracht3_wpfw.Dtos;
using Opdracht3_wpfw.Models;

namespace Opdracht3_wpfw.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AuthController(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDto request)
        {
            var user = new User { UserName = request.Username };

            // Hier wordt het wachtwoord automatisch gehasht
            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Altijd Gast, nooit Editor of Admin via registratie
            await _userManager.AddToRoleAsync(user, "Gast");

            return Ok("Gebruiker aangemaakt");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserDto request)
        {
            // Hier wordt het wachtwoord vergeleken met de hash en de cookie gezet
            var result = await _signInManager.PasswordSignInAsync(
                request.Username, request.Password,
                isPersistent: false, lockoutOnFailure: false);

            if (!result.Succeeded)
                return Unauthorized("Ongeldige gebruikersnaam of wachtwoord");

            return Ok("Ingelogd");
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            return Unauthorized();

            var roles = await _userManager.GetRolesAsync(user);

            return Ok(new
            {
                username = user.UserName,
                roles
            });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok("Uitgelogd");
        }
    }
}