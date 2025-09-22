using DAL.Context;
using DAL.Entities;
using DAL.Repositories.Implementations.Public;
using DAL.Repositories.Interfaces.UsersRepo;
using Microsoft.EntityFrameworkCore;


namespace DAL.Repositories.Implementations.UsersRepo
{


    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context): base(context)
        {
            _context = context;
        }

        public async Task<Entities.User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> CheckUserExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }


    }
}


