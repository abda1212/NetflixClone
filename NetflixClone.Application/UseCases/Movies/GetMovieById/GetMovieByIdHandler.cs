using NetflixClone.Domain.Interfaces;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Movies.GetMovieById
{
    public class GetMovieByIdHandler
    {
        private readonly IMovieRepository _movieRepository;

        public GetMovieByIdHandler(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<GetMovieByIdResponse?> Handle(GetMovieByIdRequest request)
        {
            if (!Guid.TryParse(request.MovieId, out Guid guid))
            {
                return null;
            }

            var movieId = new MovieId(guid);

            var movie = await _movieRepository.GetByIdAsync(movieId);

            if (movie == null)
            {
                return null;
            }

            return new GetMovieByIdResponse(
                movie.Id.Value.ToString(),
                movie.Title

            );
        }
    }
}
