using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Movies.GetAllMovies
{
    public class GetAllMoviesRequest
    {
        public int? Limit { get; }

        public GetAllMoviesRequest(int? limit)
        {
            Limit = limit;
        }
    }
}
