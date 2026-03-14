using NetflixClone.Domain.Interfaces;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.Services
{
    public class RecommendationPolicy
    {
        private readonly IRatingRepository _ratingRepository;
        private readonly IRecommendationModel _recommendationModel;

        public RecommendationPolicy(
            IRatingRepository ratingRepository,
            IRecommendationModel recommendationModel)
        {
            _ratingRepository = ratingRepository;
            _recommendationModel = recommendationModel;
        }

        public async Task<IEnumerable<MovieId>> GetRecommendationsForUserAsync(UserId userId, int count = 10)
        {
            var allRatings = await _ratingRepository.GetAllAsync();

            _recommendationModel.Train(allRatings);

            return _recommendationModel.Recommend(userId, count);
        }
    }
}
