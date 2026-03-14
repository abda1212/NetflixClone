using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.ValueObjects
{
    public sealed class Score : IEquatable<Score>
    {
        public double Value { get; }

        public Score(double value)
        {
            Value = value;
        }

        // Arithmetic helpers (optional but useful)
        public Score Add(Score other) => new Score(Value + other.Value);
        public Score Multiply(double factor) => new Score(Value * factor);

        // Equality
        public bool Equals(Score? other)
        {
            if (other is null) return false;
            return Value.Equals(other.Value);
        }

        public override bool Equals(object? obj)
            => obj is Score other && Equals(other);

        public override int GetHashCode()
            => Value.GetHashCode();

        public override string ToString()
            => Value.ToString();

        // Implicit conversions
        public static implicit operator double(Score score) => score.Value;
        public static implicit operator Score(double value) => new Score(value);
    }
}
