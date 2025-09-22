using DAL.Entities;
using DAL.Repositories.Interfaces.Public;
using Shared_Layer.DTOs;

namespace DAL.Repositories.Interfaces.Exercieses
{
    public interface IExerciseRepository : IGenericRepository<Exercise>
    {
        Task<IEnumerable<Exercise>> GetExercisesByLessonIdAsync(int lessonId);
        Task<IEnumerable<Exercise>> GetExercisesByTypeAsync(ExerciseType type);
        Task<IEnumerable<Exercise>> GetRandomExercisesForLessonAsync(int lessonId, int count);
    }
}
