using ImdbOracleTest.Models;
using ImdbOracleTest.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ImdbOracleTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewRepository _repo;
        private readonly UserRepository _userRepo;

        public ReviewController(IConfiguration config)
        {
            _repo = new ReviewRepository(config);
            _userRepo = new UserRepository(config);
        }

        [HttpGet("title/{titleId}")]
        public async Task<IActionResult> GetReviews(string titleId)
        {
            var reviews = await _repo.GetByTitleId(titleId);
            return Ok(reviews);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddReview([FromBody] Review review)
        {
            var username = User.Identity.Name;
            var user = await _userRepo.GetByUsername(username);
            if (user == null) return Unauthorized();

            review.UserId = user.Id;
            review.CreatedAt = DateTime.UtcNow;

            await _repo.AddReview(review);
            return Ok("Yorum eklendi.");
        }
    }
}
