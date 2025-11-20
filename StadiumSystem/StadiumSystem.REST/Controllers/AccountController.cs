using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StadiumSystem.Infrastructure.Models;

namespace StadiumSystem.REST.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<StadiumUser> _userManager;

        public AccountController(UserManager<StadiumUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole(string email, string role)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return NotFound("User not found");

            var result = await _userManager.AddToRoleAsync(user, role);
            if (result.Succeeded) return Ok($"Role {role} added to {email}");

            return BadRequest(result.Errors);
        }
    }
}