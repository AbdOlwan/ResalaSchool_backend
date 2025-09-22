using DAL.Entities;
using DAL.Repositories.Interfaces.Public;


namespace DAL.Repositories.Interfaces.UsersRepo
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<bool> CheckUserExistsAsync(string email);
    }
}
