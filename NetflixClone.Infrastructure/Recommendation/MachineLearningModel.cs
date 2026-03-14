using NetflixClone.Domain.Entities;
using NetflixClone.Domain.Interfaces;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Infrastructure.Recommendation
{
    public class MachineLearningModel : IRecommendationModel
    {
        private Dictionary<UserId, Dictionary<MovieId, double>> _normalizedRatings = new();

        public void Train(IEnumerable<Rating> ratings)
        {
            var userGroups = ratings
                .GroupBy(r => r.UserId);

            _normalizedRatings = new Dictionary<UserId, Dictionary<MovieId, double>>();

            foreach (var userGroup in userGroups)
            {
                var userId = userGroup.Key;

                var rawRatings = userGroup.ToDictionary(
                    r => r.MovieId,
                    r => (double)r.Score.Value
                );

                if (rawRatings.Count == 0)
                    continue;

                var mean = rawRatings.Values.Average();

                var normalized = rawRatings
                    .ToDictionary(k => k.Key, v => v.Value - mean);

                _normalizedRatings[userId] = normalized;
            }
        }

        public IEnumerable<MovieId> Recommend(UserId userId, int count = 10)
        {
            if (!_normalizedRatings.ContainsKey(userId))
                return Enumerable.Empty<MovieId>();

            var targetRatings = _normalizedRatings[userId];

            var similarities = new Dictionary<UserId, double>();

            foreach (var otherUser in _normalizedRatings.Keys)
            {
                if (otherUser.Equals(userId))
                    continue;

                var sim = CosineSimilarity(targetRatings, _normalizedRatings[otherUser]);

                if (sim > 0)
                    similarities[otherUser] = sim;
            }

            if (similarities.Count == 0)
                return Enumerable.Empty<MovieId>();

            var topUsers = similarities
                .OrderByDescending(s => s.Value)
                .Take(10)
                .ToList();

            var recommendations = new Dictionary<MovieId, double>();

            foreach (var (similarUser, similarityScore) in topUsers)
            {
                foreach (var (movieId, userRating) in _normalizedRatings[similarUser])
                {
                    if (targetRatings.ContainsKey(movieId))
                        continue;

                    if (!recommendations.ContainsKey(movieId))
                        recommendations[movieId] = 0;

                    recommendations[movieId] += similarityScore * userRating;
                }
            }

            return recommendations
                .OrderByDescending(r => r.Value)
                .Take(count)
                .Select(r => r.Key);
        }

        private double CosineSimilarity(
            Dictionary<MovieId, double> a,
            Dictionary<MovieId, double> b)
        {
            var commonMovies = a.Keys.Intersect(b.Keys).ToList();

            if (commonMovies.Count == 0)
                return 0;

            double dot = commonMovies.Sum(movie => a[movie] * b[movie]);

            double magA = Math.Sqrt(a.Values.Sum(x => x * x));
            double magB = Math.Sqrt(b.Values.Sum(x => x * x));

            if (magA == 0 || magB == 0)
                return 0;

            return dot / (magA * magB);
        }
    }
}
