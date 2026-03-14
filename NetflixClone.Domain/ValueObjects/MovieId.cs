using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.ValueObjects
{
    public sealed class MovieId : IEquatable<MovieId>
    {
        public Guid Value { get; }

        public MovieId(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("MovieId cannot be empty.", nameof(value));

            Value = value;
        }

        public static MovieId NewId() => new MovieId(Guid.NewGuid());

        // Equality
        public bool Equals(MovieId? other)
        {
            if (other is null) return false;
            return Value.Equals(other.Value);
        }

        public override bool Equals(object? obj)
            => obj is MovieId other && Equals(other);

        public override int GetHashCode()
            => Value.GetHashCode();

        public override string ToString()
            => Value.ToString();

        // Allow implicit conversion from Guid to MovieId
        public static implicit operator MovieId(Guid value) => new MovieId(value);

        // Allow implicit conversion to Guid
        public static implicit operator Guid(MovieId id) => id.Value;
    }
}
