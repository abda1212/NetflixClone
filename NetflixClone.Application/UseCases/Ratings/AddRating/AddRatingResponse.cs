using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Ratings.AddRating
{
    public class AddRatingResponse
    {
        public bool Success { get; }
        public string UserId { get; }
        public IEnumerable<MovieId> RecommendedMovieIds { get; }

        public AddRatingResponse(bool success, string userId, IEnumerable<MovieId> recommendedMovieIds)
        {
            Success = success;
            UserId = userId;
            RecommendedMovieIds = recommendedMovieIds;
        }
    }

}
