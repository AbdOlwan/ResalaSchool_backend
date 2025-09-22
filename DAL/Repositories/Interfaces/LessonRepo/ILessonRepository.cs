using DAL.Entities;
using DAL.Repositories.Interfaces.Public;

namespace DAL.Repositories.Interfaces.LessonRepo
{
    public interface ILessonRepository : IGenericRepository<Lesson>
    {
        Task<IEnumerable<Lesson>> GetLessonsByUnitIdAsync(int unitId);
    }

    public interface ILessonContentRepository : IGenericRepository<LessonContent> { }

    public interface IMatchingOptionRepository : IGenericRepository<MatchingOption> { }

    public interface IBadgeRepository : IGenericRepository<Badge> { }

    public interface IUserBadgeRepository : IGenericRepository<UserBadge>
    {
        Task<IEnumerable<UserBadge>> GetBadgesByUserIdAsync(int userId);
    }
}
