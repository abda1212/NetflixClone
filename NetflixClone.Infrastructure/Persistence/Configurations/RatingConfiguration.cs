using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NetflixClone.Domain.Entities;
using NetflixClone.Infrastructure.Persistence.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Infrastructure.Persistence.Configurations
{
    public class RatingConfiguration : IEntityTypeConfiguration<Rating>
    {
        public void Configure(EntityTypeBuilder<Rating> builder)
        {
            // Table Name
            builder.ToTable("Ratings");

            // Composite Key: UserId + MovieId
            builder.HasKey(r => new { r.UserId, r.MovieId });

            // UserId mapping
            builder.Property(r => r.UserId)
                .HasConversion(new UserIdConverter())
                .IsRequired();

            // MovieId mapping
            builder.Property(r => r.MovieId)
                .HasConversion(new MovieIdConverter())
                .IsRequired();

            // Score mapping (VO → double)
            builder.Property(r => r.Score)
                .HasConversion(new ScoreConverter())
                .IsRequired();
        }
    }
}
