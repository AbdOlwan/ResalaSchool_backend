using DAL.Entities;
using DAL.Repositories.Interfaces.Public;

namespace DAL.Repositories.Interfaces.Headers
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<IEnumerable<Course>> GetCoursesByGradeIdAsync(int gradeId);
        Task<IEnumerable<Course>> GetCoursesByTermIdAsync(int termId);
    }
}
