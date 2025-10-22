using ImdbOracleTest.Models;
using ImdbOracleTest.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ImdbOracleTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TitleController : Controller
    {

        private readonly TitleRepository _repo;

        public TitleController(TitleRepository repo)
        {
            _repo = repo;
        }

        //GET: api/title
        [HttpGet]
        public IActionResult GetAllTitles()
        {
            var titles = _repo.GetAllTitles();
            return Ok(titles);

        }
        //GET: api/title/titleid
        [HttpGet("{id}")]
        public IActionResult GetTitleById(string id)
        {
            var title = _repo.GetTitleById(id);
            if (title == null)
                return NotFound("Title not found");

            return Ok(title);
        }

        // POST: api/title
        [HttpPost]
        [Authorize]
        public IActionResult CreateTitle([FromBody] Title title)
        {
            _repo.AddTitle(title);
            return Ok("New title added successfully!");
        }
        
        [HttpGet("details/{id}")]
        public IActionResult GetTitleDetailsById(string id)
        {
            var title = _repo.GetTitleDetailsById(id);
            if (title == null) return NotFound("Title not Found");
            return Ok(title);
        }
        // PUT: api/title/{id}
        [HttpPut("{id}")]
        [Authorize]
        public IActionResult UpdateTitle(string id, [FromBody] Title title)
        {
            var existing = _repo.GetTitleById(id);
            if (existing == null)
                return NotFound("Title not found");

            title.TitleId = id; // id'yi koru
            _repo.UpdateTitle(title);
            return Ok("Title updated successfully!");
        }

        // DELETE: api/title/{id}
        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult DeleteTitle(string id)
        {
            var existing = _repo.GetTitleById(id);
            if (existing == null)
                return NotFound("Title not found");

            _repo.DeleteTitle(id);
            return Ok("Title deleted successfully!");
        }
        [HttpGet("top-rated")]
        public ActionResult<List<TitleSummaryDto>> GetTopRated([FromQuery] float minRating = 7.5f)
        {
            try
            {
                var titles = _repo.GetTopRatedTitles(minRating);
                return Ok(titles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("by-genre/{genreName}")]
        public ActionResult<List<TitleSummaryDto>> GetTitlesByGenre(string genreName)
        {
            try
            {
                var titles = _repo.GetTitlesByGenreName(genreName);
                return Ok(titles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}
