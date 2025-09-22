using DAL.Context;
using DAL.Entities;
using DAL.Repositories.Implementations.Public;

using DAL.Repositories.Interfaces.LessonRepo;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories.Implementations.LessonsRepo
{
    public class LessonRepository : GenericRepository<Lesson>, ILessonRepository
    {
        private readonly AppDbContext _context;
        public LessonRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Lesson>> GetLessonsByUnitIdAsync(int unitId)
        {
            return await _context.Lessons.Where(l => l.UnitId == unitId).ToListAsync();
        }
    }


    public class LessonContentRepository : GenericRepository<LessonContent>, ILessonContentRepository
    {
        public LessonContentRepository(AppDbContext context) : base(context) { }
    }

    public class MatchingOptionRepository : GenericRepository<MatchingOption>, IMatchingOptionRepository
    {
        public MatchingOptionRepository(AppDbContext context) : base(context) { }
    }

    public class BadgeRepository : GenericRepository<Badge>, IBadgeRepository
    {
        public BadgeRepository(AppDbContext context) : base(context) { }
    }

    public class UserBadgeRepository : GenericRepository<UserBadge>, IUserBadgeRepository
    {
        private readonly AppDbContext _context;
        public UserBadgeRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserBadge>> GetBadgesByUserIdAsync(int userId)
        {
            return await _context.UserBadges
                                 .Include(ub => ub.Badge) // لجلب تفاصيل الوسام
                                 .Where(ub => ub.UserId == userId)
                                 .ToListAsync();
        }
    }
}
