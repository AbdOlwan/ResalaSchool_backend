using DAL.Context;
using DAL.Entities;
using DAL.Repositories.Implementations.Public;
using DAL.Repositories.Interfaces.Exercieses;
using Microsoft.EntityFrameworkCore;
using Shared_Layer.DTOs;

namespace DAL.Repositories.Implementations.Exercieses
{
    public class ExerciseRepository : GenericRepository<Exercise>, IExerciseRepository
    {
        private readonly AppDbContext _context;

        public ExerciseRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Exercise>> GetExercisesByLessonIdAsync(int lessonId)
        {
            // نستخدم Include لجلب الخيارات مع السؤال في استعلام واحد
            return await _context.Exercises
                                 .Include(e => e.Options)
                                 .Include(e => e.MatchingOptions)
                                 .Where(e => e.LessonId == lessonId)
                                 .OrderBy(e => e.Order) // ترتيب حسب Order
                                 .ToListAsync();
        }

        public async Task<IEnumerable<Exercise>> GetExercisesByTypeAsync(ExerciseType type)
        {
            return await _context.Exercises
                                 .Where(e => e.Type == type)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<Exercise>> GetRandomExercisesForLessonAsync(int lessonId, int count)
        {
            return await _context.Exercises
                                 .Where(e => e.LessonId == lessonId)
                                 .OrderBy(r => Guid.NewGuid()) // طريقة بسيطة لعمل ترتيب عشوائي
                                 .Take(count)
                                 .Include(e => e.Options)
                                 .ToListAsync();
        }
    }
}
