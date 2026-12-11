using _3TA_App.DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3TA_App.BLL.Services
{
    public class IUserServices
    {
        public interface IUserService
        {
            Task<IEnumerable<Users>> GetUsers();
            Task CreateUser(Users user);
        }
    }
}
