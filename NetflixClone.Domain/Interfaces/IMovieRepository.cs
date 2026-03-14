using NetflixClone.Domain.Entities;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.Interfaces
{
      public interface IMovieRepository
    {
        Task<Movie?> GetByIdAsync(MovieId id);
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<IEnumerable<Movie>> GetByGenreAsync(string genre);

        Task AddAsync(Movie movie);
    }
}
