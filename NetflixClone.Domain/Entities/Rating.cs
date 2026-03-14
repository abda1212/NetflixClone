using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.Entities
{
    public class Rating
    {
        public UserId UserId { get; }
        public MovieId MovieId { get; }
        public Score Score { get; }

        public Rating(UserId userId, MovieId movieId, Score score)
        {
            UserId = userId;
            MovieId = movieId;
            Score = score;
        }
    }
}
