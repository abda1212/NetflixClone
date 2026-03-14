using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Movies.RecommendMoviesForUser
{
    public class RecommendMoviesRequest
    {
        public string UserId { get; }
        public int Count { get; }

        public RecommendMoviesRequest(string userId, int count = 10)
        {
            UserId = userId;
            Count = count;
        }
    }
}
