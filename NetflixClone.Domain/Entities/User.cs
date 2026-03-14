using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.Entities
{
    public class User
    {
        public UserId Id { get; }
        public string Name { get; }

        public User(UserId id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
