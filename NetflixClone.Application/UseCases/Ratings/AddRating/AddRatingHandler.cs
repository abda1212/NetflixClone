using NetflixClone.Domain.Entities;
using NetflixClone.Domain.Interfaces;
using NetflixClone.Domain.Services;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Ratings.AddRating
{
    public class AddRatingHandler
    {
        private readonly IRatingRepository _ratingRepository;
        private readonly RecommendationPolicy _recommendationPolicy;

        public AddRatingHandler(
            IRatingRepository ratingRepository,
            RecommendationPolicy recommendationPolicy)
        {
            _ratingRepository = ratingRepository;
            _recommendationPolicy = recommendationPolicy;
        }

        public async Task<AddRatingResponse> Handle(AddRatingRequest request)
        {
            // -----------------------------
            // 1. Auto-generate UserId if missing or invalid
            // -----------------------------
            Guid userGuid;

            if (string.IsNullOrWhiteSpace(request.UserId) || !Guid.TryParse(request.UserId, out userGuid))
            {
                // Generate new userId for anonymous session
                userGuid = Guid.NewGuid();
            }

            var userId = new UserId(userGuid);

            // -----------------------------
            // 2. Validate MovieId (must be valid GUID)
            // -----------------------------
            if (!Guid.TryParse(request.MovieId, out Guid movieGuid))
            {
                return new AddRatingResponse(
                    success: false,
                    userId: userGuid.ToString(),
                    recommendedMovieIds: Array.Empty<MovieId>()
                );
            }

            var movieId = new MovieId(movieGuid);

            // -----------------------------
            // 3. Create Score VO
            // -----------------------------
            var score = new Score(request.Score);

            // -----------------------------
            // 4. Create Rating entity
            // -----------------------------
            var rating = new Rating(userId, movieId, score);

            // -----------------------------
            // 5. Save Rating in repository
            // -----------------------------
            await _ratingRepository.AddAsync(rating);

            // -----------------------------
            // 6. Generate Recommendations
            // -----------------------------
            var recommendedMovies = await _recommendationPolicy
                .GetRecommendationsForUserAsync(userId, 10);

            // -----------------------------
            // 7. Return with generated/validated userId
            // -----------------------------
            return new AddRatingResponse(
                success: true,
                userId: userGuid.ToString(),
                recommendedMovieIds: recommendedMovies
            );
        }

    }
}
