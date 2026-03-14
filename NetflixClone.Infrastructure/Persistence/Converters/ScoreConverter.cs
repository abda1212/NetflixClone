using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Infrastructure.Persistence.Converters
{
    internal class ScoreConverter : ValueConverter<Score, double>
    {
        public ScoreConverter()
            : base(
                  score => score.Value,        
                  value => new Score(value)    
                  )
        {
        }
    }
}
