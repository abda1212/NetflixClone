using Microsoft.EntityFrameworkCore;
using NetflixClone.Domain.Entities;
using NetflixClone.Domain.Interfaces;
using NetflixClone.Domain.ValueObjects;
using NetflixClone.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Infrastructure.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly RecommendationDbContext _context;

        public MovieRepository(RecommendationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _context.Movies.ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(MovieId movieId)
        {
            return await _context.Movies
                .FirstOrDefaultAsync(m => m.Id == movieId);
        }
        public async Task<IEnumerable<Movie>> GetByGenreAsync(string genre)
        {
            return await _context.Movies
                .Where(m => m.Genre == genre)
                .ToListAsync();
        }

        public async Task AddAsync(Movie movie)
        {
            await _context.Movies.AddAsync(movie);
            await _context.SaveChangesAsync();
        }

    }
}
