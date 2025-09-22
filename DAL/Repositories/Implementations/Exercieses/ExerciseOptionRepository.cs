using DAL.Context;
using DAL.Entities;
using DAL.Repositories.Implementations.Public;
using DAL.Repositories.Interfaces.Exercieses;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories.Implementations.Exercieses
{
    public class ExerciseOptionRepository : GenericRepository<ExerciseOption>, IExerciseOptionRepository
    {
        private readonly AppDbContext _context;
        public ExerciseOptionRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ExerciseOption>> GetOptionsByExerciseIdAsync(int exerciseId)
        {
            return await _context.ExerciseOptions.Where(o => o.ExerciseId == exerciseId).ToListAsync();
        }
    }
}
