using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Ratings.AddRating
{
    public class AddRatingRequest
    {
        public string? UserId { get; }
        public string MovieId { get; }
        public double Score { get; }

        public AddRatingRequest(string? userId, string movieId, double score)
        {
            UserId = userId;
            MovieId = movieId;
            Score = score;
        }

    }
}
