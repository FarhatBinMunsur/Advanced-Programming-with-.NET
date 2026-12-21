using _3Ta.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3Ta.BLL.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetUsers();
        Task CreateUser(User user);
    }
}
