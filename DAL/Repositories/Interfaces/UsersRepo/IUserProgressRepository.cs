using DAL.Entities;
using DAL.Repositories.Interfaces.Public;

namespace DAL.Repositories.Interfaces.UsersRepo
{
    public interface IUserProgressRepository : IGenericRepository<UserProgress>
    {
        Task<UserProgress?> GetUserProgressAsync(int userId, int lessonId);
        Task<IEnumerable<UserProgress>> GetUserProgressByUserIdAsync(int userId);
        Task<int> GetUserTotalPointsAsync(int userId);
        Task<IEnumerable<UserProgress>> GetProgressForLessonsAsync(int userId, IEnumerable<int> lessonIds);
    }
}
