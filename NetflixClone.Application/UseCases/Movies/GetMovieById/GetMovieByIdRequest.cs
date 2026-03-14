using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Movies.GetMovieById
{
    public class GetMovieByIdRequest
    {
        public string MovieId { get; }

        public GetMovieByIdRequest(string movieId)
        {
            MovieId = movieId;
        }
    }
}
