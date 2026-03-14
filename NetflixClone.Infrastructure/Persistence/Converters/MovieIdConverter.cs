using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Infrastructure.Persistence.Converters
{
    internal class MovieIdConverter : ValueConverter<MovieId, Guid>
    {
        public MovieIdConverter()
          : base(
                id => id.Value,           
                value => new MovieId(value) 
                )
        {
        }
    }
}
