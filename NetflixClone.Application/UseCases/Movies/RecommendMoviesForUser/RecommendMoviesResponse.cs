using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Movies.RecommendMoviesForUser
{
    public class RecommendMoviesResponse
    {
        public IReadOnlyList<string> MovieIds { get; }

        public RecommendMoviesResponse(IReadOnlyList<string> movieIds)
        {
            MovieIds = movieIds;
        }
    }
}
