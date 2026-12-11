using _3TA_App.DAL.Model;
using _3TA_App.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3TA_App.BLL.Services
{
    public class UserServices:IUserServices
    {
        private readonly IUserRepository _repo;
        public UserServices(IUserRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<Users>> GetUsers()
        {
            return await _repo.GetUsers();
        }

        public async Task CreateUser(Users user)
        {
            await _repo.CreateUser(user);
        }
    }
}
