using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NetflixClone.Application.UseCases.Movies.RecommendMoviesForUser;

namespace NetflixClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecommendationController : ControllerBase
    {
        private readonly RecommendMoviesHandler _recommendMoviesHandler;

        public RecommendationController(RecommendMoviesHandler recommendMoviesHandler)
        {
            _recommendMoviesHandler = recommendMoviesHandler;
        }

        // GET: api/recommendation/{userId}?count=10
        [HttpGet("{userId}")]
        public async Task<IActionResult> RecommendMovies(Guid userId, [FromQuery] int count = 10)
        {
            // Build request DTO
            var request = new RecommendMoviesRequest(userId.ToString(), count);

            // Execute use case
            var response = await _recommendMoviesHandler.Handle(request);

            if (response == null || response.MovieIds.Count == 0)
                return NotFound("No recommendations available for this user.");


            return Ok(response);
        }
    }
}
