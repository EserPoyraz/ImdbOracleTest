using BCrypt.Net;
using ImdbOracleTest.DTOs;
using ImdbOracleTest.models;
using ImdbOracleTest.Repositories;
using ImdbOracleTest.Services;
using Microsoft.AspNetCore.Mvc;

namespace ImdbOracleTest.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private static List<User> users = new();
        private readonly TokenService _tokenService;
        private readonly UserRepository _userRepo;

        public AuthController(TokenService tokenService, IConfiguration configuration) // Add IConfiguration parameter
        {
            _tokenService = tokenService;
            _userRepo = new UserRepository(configuration); // Pass IConfiguration to UserRepository
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var user = await _userRepo.GetByUsername(dto.Username);
            if (user == null || user.PasswordHash != dto.Password)
                return Unauthorized("Kullanıcı adı veya şifre hatalı.");
            var token = _tokenService.GenerateToken(user.Id.ToString(), user.Username);
            return Ok(new { Token = token });
        
        }



        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            var existing = await _userRepo.GetByUsername(dto.Username);
            if (existing != null)
                return BadRequest("Bu kullanıcı zaten kayıtlı.");

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = dto.Password // burada hash yoksa direkt yaz
            };

            await _userRepo.AddUser(user);
            return Ok("Kayıt başarılı.");
        }
    }
}
