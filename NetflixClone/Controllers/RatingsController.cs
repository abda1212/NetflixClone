using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NetflixClone.Application.UseCases.Ratings.AddRating;

namespace NetflixClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingsController : ControllerBase
    {
        private readonly AddRatingHandler _addRatingHandler;

        public RatingsController(AddRatingHandler addRatingHandler)
        {
            _addRatingHandler = addRatingHandler;
        }

        [HttpPost]
        public async Task<IActionResult> AddRating([FromBody] AddRatingRequest request)
        {
            Console.WriteLine($"[RATING] UserId: {request.UserId}, MovieId: {request.MovieId}, Score: {request.Score}");

            var response = await _addRatingHandler.Handle(request);

            if (!response.Success)
                return BadRequest("Invalid MovieId or UserId");

            return Ok(response);
        }

    }
}
