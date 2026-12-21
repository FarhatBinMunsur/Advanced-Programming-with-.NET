using _3Ta.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3Ta.DAL.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetUsers();

        Task CreateUser(User user);
    }
}
