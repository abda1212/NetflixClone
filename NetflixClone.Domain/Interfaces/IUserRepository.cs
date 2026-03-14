using NetflixClone.Domain.Entities;
using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.Interfaces
{
     public interface IUserRepository
    {
        Task<User?> GetByIdAsync(UserId id);
        Task<IEnumerable<User>> GetAllAsync();

        Task AddAsync(User user);
    }
}
