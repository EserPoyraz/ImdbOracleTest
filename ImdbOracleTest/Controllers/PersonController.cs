using ImdbOracleTest.DTOs;
using ImdbOracleTest.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace ImdbOracleTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly PersonRepository _repo;

        public PersonController(PersonRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        [Authorize]
        public IActionResult AddPerson([FromBody] AddPersonRequestDto dto)
        {
            if(string.IsNullOrEmpty(dto.NId) || string.IsNullOrEmpty(dto.Name))
                return BadRequest("Id ve isim boş olamaz");
            _repo.AddNewPerson(dto.NId, dto.Name, dto.BirthYear, dto.DeathYear);

            if(dto.ProfessionIds != null && dto.ProfessionIds.Any())
            {
                _repo.AddProffesionsToPerson(dto.NId, dto.ProfessionIds);
            }
            return Ok("Kişi Başarıyla Eklendi");
        }

        [HttpGet("profession/{profId}")]
        public IActionResult GetPersonsByProfession(int profId)
        {
            var people = _repo.GetPersonsByProfessionId(profId);
            return Ok(people);
        }
        // GET: api/person/directors/tt1234567
        [HttpGet("directors/{titleId}")]
        public IActionResult GetDirectorsByTitleId(string titleId)
        {
            var result = _repo.GetDirectorsByTitleId(titleId);
            return Ok(result);
        }

        // GET: api/person/writers/tt1234567
        [HttpGet("writers/{titleId}")]
        public IActionResult GetWritersByTitleId(string titleId)
        {
            var result = _repo.GetWritersByTitleId(titleId);
            return Ok(result);
        }
        // GET: api/person/actors/{titleId}
        [HttpGet("actors/{titleId}")]
        public IActionResult GetActorsByTitleId(string titleId)
        {
            var result = _repo.GetActorsByTitleId(titleId);
            return Ok(result);
        }

        [HttpGet("search/character/{characterName}")]
        public ActionResult<List<PersonSummaryDto>> SearchByCharacter(string characterName)
        {
            try
            {
                var result = _repo.GetPersonsByCharacterName(characterName);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("details/{nameId}")]
        public ActionResult<PersonDetailDto> GetPersonDetails(string nameId)
        {
            try
            {
                var person = _repo.GetPersonDetails(nameId);
                if (person == null) return NotFound();
                return Ok(person);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }



    }
}
