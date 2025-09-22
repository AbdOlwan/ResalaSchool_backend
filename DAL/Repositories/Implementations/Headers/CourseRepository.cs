using DAL.Context;
using DAL.Entities;
using DAL.Repositories.Implementations.Public;
using DAL.Repositories.Interfaces.Headers;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories.Implementations.Headers
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetCoursesByGradeIdAsync(int gradeId)
        {
            return await _context.Courses.Where(c => c.GradeId == gradeId).ToListAsync();
        }

        public async Task<IEnumerable<Course>> GetCoursesByTermIdAsync(int termId)
        {
            return await _context.Courses.Where(c => c.TermId == termId).ToListAsync();
        }
    }
}
