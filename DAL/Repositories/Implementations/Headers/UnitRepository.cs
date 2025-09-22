using DAL.Context;
using DAL.Entities;
using DAL.Repositories.Implementations.Public;
using DAL.Repositories.Interfaces.Headers;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories.Implementations.Headers
{
    public class UnitRepository : GenericRepository<Unit>, IUnitRepository
    {
        private readonly AppDbContext _context;
        public UnitRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Unit>> GetUnitsByCourseIdAsync(int courseId)
        {
            return await _context.Units.Where(u => u.CourseId == courseId).ToListAsync();
        }
    }
}
