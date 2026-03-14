using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NetflixClone.Application.UseCases.Movies.GetAllMovies;
using NetflixClone.Application.UseCases.Movies.GetMovieById;

namespace NetflixClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly GetAllMoviesHandler _getAllMoviesHandler;
        private readonly GetMovieByIdHandler _getMovieByIdHandler;

        public MoviesController(
            GetAllMoviesHandler getAllMoviesHandler,
            GetMovieByIdHandler getMovieByIdHandler)
        {
            _getAllMoviesHandler = getAllMoviesHandler;
            _getMovieByIdHandler = getMovieByIdHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMovies([FromQuery] int? limit)
        {
            var response = await _getAllMoviesHandler
                .HandleAsync(new GetAllMoviesRequest(limit));

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieById(Guid id)
        {
            var request = new GetMovieByIdRequest(id.ToString());

            var response = await _getMovieByIdHandler.Handle(request);

            if (response == null)
                return NotFound("Movie not found.");

            return Ok(response);
        }
    }
}
