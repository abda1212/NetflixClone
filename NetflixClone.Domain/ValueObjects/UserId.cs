using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.ValueObjects
{
    public sealed class UserId : IEquatable<UserId>
    {
        public Guid Value { get; }

        public UserId(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("UserId cannot be empty.", nameof(value));

            Value = value;
        }

        public static UserId NewId() => new UserId(Guid.NewGuid());

        // Equality
        public bool Equals(UserId? other)
        {
            if (other is null) return false;
            return Value.Equals(other.Value);
        }

        public override bool Equals(object? obj)
            => obj is UserId other && Equals(other);

        public override int GetHashCode()
            => Value.GetHashCode();

        public override string ToString()
            => Value.ToString();

        // Implicit conversions
        public static implicit operator Guid(UserId id) => id.Value;
        public static implicit operator UserId(Guid value) => new UserId(value);
    }
}
