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
    public class RatingRepository : IRatingRepository
    {
        private readonly RecommendationDbContext _context;

        public RatingRepository(RecommendationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Rating>> GetAllAsync()
        {
            return await _context.Ratings.ToListAsync();
        }

        public async Task<IEnumerable<Rating>> GetByUserIdAsync(UserId userId)
        {
            return await _context.Ratings
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Rating>> GetByMovieIdAsync(MovieId movieId)
        {
            return await _context.Ratings
                .Where(r => r.MovieId == movieId)
                .ToListAsync();
        }

        public async Task AddAsync(Rating rating)
        {
            await _context.Ratings.AddAsync(rating);
            await _context.SaveChangesAsync();
        }
    }
}
