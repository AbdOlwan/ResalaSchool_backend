using DAL.Repositories.Interfaces.Exercieses;
using DAL.Repositories.Interfaces.Headers;
using DAL.Repositories.Interfaces.LessonRepo;
using DAL.Repositories.Interfaces.UsersRepo;

namespace DAL.Repositories.Interfaces.Public
{
    public interface IUnitOfWork : IDisposable
    {
        IPhaseRepository Phases { get; }
        IGradeRepository Grades { get; }
        ITermRepository Terms { get; }
        ICourseRepository Courses { get; }
        IUnitRepository Units { get; }
        ILessonRepository Lessons { get; }
        IExerciseRepository Exercises { get; }
        IExerciseOptionRepository ExerciseOptions { get; }
        IUserExerciseAttemptRepository UserExerciseAttempts { get; }
        IUserRepository Users { get; }
        IUserProgressRepository UserProgress { get; }

        // --- الإضافات الجديدة ---
        ILessonContentRepository LessonContents { get; }
        IMatchingOptionRepository MatchingOptions { get; }
        IBadgeRepository Badges { get; }
        IUserBadgeRepository UserBadges { get; }

        Task<int> SaveChangesAsync();
    }
}
