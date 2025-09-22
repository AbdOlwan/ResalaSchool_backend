using DAL.Entities;
using DAL.Repositories.Interfaces.Public;

namespace DAL.Repositories.Interfaces.Headers
{
    public interface IUnitRepository : IGenericRepository<Unit>
    {
        Task<IEnumerable<Unit>> GetUnitsByCourseIdAsync(int courseId);
    }
}
