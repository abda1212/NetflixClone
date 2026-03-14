using NetflixClone.Domain.Entities;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.Interfaces
{
     public interface IRecommendationModel
    {
        void Train(IEnumerable<Rating> ratings);

        IEnumerable<MovieId> Recommend(UserId userId, int count = 10);
    }
}
