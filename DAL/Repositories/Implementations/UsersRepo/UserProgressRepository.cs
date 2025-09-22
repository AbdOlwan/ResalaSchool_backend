using DAL.Context;
using DAL.Entities;
using DAL.Repositories.Implementations.Public;
using DAL.Repositories.Interfaces.UsersRepo;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories.Implementations.UsersRepo
{
    public class UserProgressRepository : GenericRepository<UserProgress>, IUserProgressRepository
    {
        private readonly AppDbContext _context;
        public UserProgressRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<UserProgress?> GetUserProgressAsync(int userId, int lessonId)
        {
            return await _context.UserProgress.FirstOrDefaultAsync(up => up.UserId == userId && up.LessonId == lessonId);
        }

        public async Task<IEnumerable<UserProgress>> GetUserProgressByUserIdAsync(int userId)
        {
            return await _context.UserProgress.Where(up => up.UserId == userId).ToListAsync();
        }

        public async Task<int> GetUserTotalPointsAsync(int userId)
        {
            return await _context.UserProgress
                                 .Where(up => up.UserId == userId)
                                 .SumAsync(up => up.PointsEarned);
        }

        public async Task<IEnumerable<UserProgress>> GetProgressForLessonsAsync(int userId, IEnumerable<int> lessonIds)
        {
            return await _context.UserProgress
                                 .Where(up => up.UserId == userId && lessonIds.Contains(up.LessonId))
                                 .ToListAsync();
        }
    }
}
