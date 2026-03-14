using NetflixClone.Domain.Entities;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Movies.GetAllMovies
{
    public class GetAllMoviesResponse
    {
        public IEnumerable<Movie> Movies { get; }

        public GetAllMoviesResponse(IEnumerable<Movie> movies)
        {
            Movies = movies;
        }
    }
}
