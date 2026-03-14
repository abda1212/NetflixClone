using NetflixClone.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Movies.GetAllMovies
{
    public class GetAllMoviesHandler
    {
        private readonly IMovieRepository _movieRepository;

        private const int DefaultLimit = 100;
        private const int MaxLimit = 100;

        public GetAllMoviesHandler(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<GetAllMoviesResponse> HandleAsync(GetAllMoviesRequest request)
        {
            var movies = await _movieRepository.GetAllAsync();

            var limit = request?.Limit ?? DefaultLimit;

            if (limit > MaxLimit)
                limit = MaxLimit;

            var limitedMovies = movies.Take(limit).ToList();

            return new GetAllMoviesResponse(limitedMovies);
        }
    }
}
