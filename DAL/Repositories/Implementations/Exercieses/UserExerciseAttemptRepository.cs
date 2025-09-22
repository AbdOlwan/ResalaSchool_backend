using DAL.Context;
using DAL.Entities;
using DAL.Repositories.Implementations.Public;
using DAL.Repositories.Interfaces.Exercieses;


namespace DAL.Repositories.Implementations.Exercieses
{
    public class UserExerciseAttemptRepository : GenericRepository<UserExerciseAttempt>, IUserExerciseAttemptRepository
    {
        public UserExerciseAttemptRepository(AppDbContext context) : base(context)
        {
        }
    }
}
