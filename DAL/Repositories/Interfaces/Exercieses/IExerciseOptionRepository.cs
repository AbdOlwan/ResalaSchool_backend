using DAL.Entities;
using DAL.Repositories.Interfaces.Public;

namespace DAL.Repositories.Interfaces.Exercieses
{
    public interface IExerciseOptionRepository : IGenericRepository<ExerciseOption>
    {
        Task<IEnumerable<ExerciseOption>> GetOptionsByExerciseIdAsync(int exerciseId);
    }
}
