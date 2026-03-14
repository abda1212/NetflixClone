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
    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            // Table name
            builder.ToTable("Movies");

            // Primary Key: MovieId VO mapped to Guid
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Id)
                .HasConversion(new MovieIdConverter())
                .ValueGeneratedNever()
                .IsRequired();

            // Title column
            builder.Property(m => m.Title)
                .HasMaxLength(200)
                .IsRequired();

            // Genre column
            builder.Property(m => m.Genre)
                .HasMaxLength(100)
                .IsRequired();

            // ReleaseYear column
            builder.Property(m => m.ReleaseYear)
                .IsRequired();
        }
    }
}
