using DAL.Entities;
using DAL.Repositories.Interfaces.Public;

namespace DAL.Repositories.Interfaces.Headers
{
    public interface IGradeRepository : IGenericRepository<Grade>
    {
        Task<IEnumerable<Grade>> GetGradesByPhaseIdAsync(int phaseId);
    }
}
