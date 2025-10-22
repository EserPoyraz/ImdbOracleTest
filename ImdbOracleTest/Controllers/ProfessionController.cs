using ImdbOracleTest.Repositories;
using ImdbOracleTest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace ImdbOracleTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfessionController : ControllerBase
    {
        private readonly ProfessionRepository _repo;

        public ProfessionController(ProfessionRepository repo)
        {
            _repo = repo;
        }

        //GET: api/profession
        [HttpGet]
        public IActionResult GetAll()
        {
            var professions = _repo.GetAllProfessions();
            return Ok(professions);
        }
        //POST: api/profession
        [HttpPost]
        [Authorize]
        public IActionResult Add([FromBody] string professionName)
        {
            if (string.IsNullOrWhiteSpace(professionName))
                return BadRequest("Profession name cannot be empty.");
            _repo.AddProfession(professionName);
            return Ok("Profession added successfully");
        }

    }
}
