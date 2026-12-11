using _3TA_App.DAL.Model;

namespace _3TA_App.DAL.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<Users>> GetUsers();

        Task CreateUser(Users user);

    }
}
