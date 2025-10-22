using ImdbOracleTest.models;
using ImdbOracleTest.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ImdbOracleTest.Controllers
{   [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserRepository _userRepo;
        public UserController(UserRepository userRepo)
        {
            _userRepo = userRepo;
        }
        [Authorize]
        [HttpGet("Profile")]
        public async Task<IActionResult> Profile()
        {
            var username = User.Identity.Name;
            var user = await _userRepo.GetByUsername(username);

            if (user == null)
                return NotFound();

            return Ok(new
            {
                user.Id,
                user.Username
            });
        }
    }
}
