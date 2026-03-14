using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.ValueObjects
{
    public sealed class RatingValue : IEquatable<RatingValue>
    {
        public int Value { get; }

        public RatingValue(int value)
        {
            if (value < 1 || value > 5)
                throw new ArgumentOutOfRangeException(nameof(value), "Rating must be between 1 and 5.");

            Value = value;
        }

        public bool Equals(RatingValue? other)
        {
            if (other is null) return false;
            return Value == other.Value;
        }

        public override bool Equals(object? obj)
            => obj is RatingValue other && Equals(other);

        public override int GetHashCode()
            => Value.GetHashCode();

        public override string ToString()
            => Value.ToString();

        public static implicit operator int(RatingValue rating) => rating.Value;
        public static implicit operator RatingValue(int value) => new RatingValue(value);
    }
}
