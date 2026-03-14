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
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // Table name
            builder.ToTable("Users");

            // Primary key (UserId VO mapped to Guid)
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                .HasConversion(new UserIdConverter())
                .ValueGeneratedNever()
                .IsRequired();

            // Name column
            builder.Property(u => u.Name)
                .HasMaxLength(100)
                .IsRequired();
        }
    }
}
