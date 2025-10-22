using ImdbOracleTest.DTOs;
using ImdbOracleTest.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ImdbOracleTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EpisodeController : ControllerBase
    {
        private readonly EpisodeRepository _repo;

        public EpisodeController(EpisodeRepository repo)
        {
            _repo = repo;
        }

        // GET: api/episode/by-title/tt1234567
        [HttpGet("by-title/{parentId}")]
        public IActionResult GetEpisodes(string parentId)
        {
            var episodes = _repo.GetEpisodesByParentTitleId(parentId);
            if (episodes.Count == 0)
                return NotFound("No episodes found for this title.");

            return Ok(episodes);
        }
        [HttpPost]
        [Authorize]
        public IActionResult AddEpisode([FromBody] AddEpisodeRequestDto dto)
        {
            _repo.AddEpisode(dto);
            return Ok("Yeni bölüm başarıyla eklendi!");
        }
    }
}
