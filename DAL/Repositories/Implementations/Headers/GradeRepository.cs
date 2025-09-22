using DAL.Context;
using DAL.Entities;
using DAL.Repositories.Implementations.Public;
using DAL.Repositories.Interfaces.Headers;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories.Implementations.Headers
{
    public class GradeRepository : GenericRepository<Grade>, IGradeRepository
    {
        private readonly AppDbContext _context;
        public GradeRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Grade>> GetGradesByPhaseIdAsync(int phaseId)
        {
            return await _context.Grades.Where(g => g.PhaseId == phaseId).ToListAsync();
        }
    }
}
