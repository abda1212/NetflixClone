using NetflixClone.Domain.Entities;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.Interfaces
{
     public interface IRatingRepository
    {
        Task<IEnumerable<Rating>> GetAllAsync();

        Task<IEnumerable<Rating>> GetByUserIdAsync(UserId userId);
        Task<IEnumerable<Rating>> GetByMovieIdAsync(MovieId movieId);

        Task AddAsync(Rating rating);
    }
}
