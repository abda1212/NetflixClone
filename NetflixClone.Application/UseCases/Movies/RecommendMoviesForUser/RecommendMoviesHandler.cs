using NetflixClone.Domain.Services;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Movies.RecommendMoviesForUser
{
    public class RecommendMoviesHandler
    {
        private readonly RecommendationPolicy _recommendationPolicy;

        public RecommendMoviesHandler(RecommendationPolicy recommendationPolicy)
        {
            _recommendationPolicy = recommendationPolicy;
        }

        public async Task<RecommendMoviesResponse?> Handle(RecommendMoviesRequest request)
        {
            // Validate and convert UserId
            if (!Guid.TryParse(request.UserId, out Guid userGuid))
                return null;

            var userId = new UserId(userGuid);

            // Call domain policy
            var recommendedMovieIds = await _recommendationPolicy
                .GetRecommendationsForUserAsync(userId, request.Count);

            // Map domain MovieId -> string for API
            var result = recommendedMovieIds
                .Select(m => m.Value.ToString())
                .ToList();

            return new RecommendMoviesResponse(result);
        }
    }
}
