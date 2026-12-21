using _3Ta.DAL.Models;
using _3Ta.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3Ta.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<User>> GetUsers()
        {
            return await _repo.GetUsers();
        }

        public async Task CreateUser(User user)
        {
            await _repo.CreateUser(user);
        }

    }
}
