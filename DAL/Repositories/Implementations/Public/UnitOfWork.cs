using DAL.Context;
using DAL.Repositories.Implementations.Exercieses;
using DAL.Repositories.Implementations.Headers;
using DAL.Repositories.Implementations.LessonsRepo;
using DAL.Repositories.Implementations.UsersRepo;
using DAL.Repositories.Interfaces.Exercieses;
using DAL.Repositories.Interfaces.Headers;
using DAL.Repositories.Interfaces.LessonRepo;
using DAL.Repositories.Interfaces.Public;
using DAL.Repositories.Interfaces.UsersRepo;

namespace DAL.Repositories.Implementations.Public
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IPhaseRepository Phases { get; private set; }
        public IGradeRepository Grades { get; private set; }
        public ITermRepository Terms { get; private set; }
        public ICourseRepository Courses { get; private set; }
        public IUnitRepository Units { get; private set; }
        public ILessonRepository Lessons { get; private set; }
        public IExerciseRepository Exercises { get; private set; }
        public IExerciseOptionRepository ExerciseOptions { get; private set; }
        public IUserExerciseAttemptRepository UserExerciseAttempts { get; private set; }
        public IUserRepository Users { get; private set; }
        public IUserProgressRepository UserProgress { get; private set; }

        // --- الإضافات الجديدة ---
        public ILessonContentRepository LessonContents { get; private set; }
        public IMatchingOptionRepository MatchingOptions { get; private set; }
        public IBadgeRepository Badges { get; private set; }
        public IUserBadgeRepository UserBadges { get; private set; }


        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Phases = new PhaseRepository(_context);
            Grades = new GradeRepository(_context);
            Terms = new TermRepository(_context);
            Courses = new CourseRepository(_context);
            Units = new UnitRepository(_context);
            Lessons = new LessonRepository(_context);
            Exercises = new ExerciseRepository(_context);
            ExerciseOptions = new ExerciseOptionRepository(_context);
            UserExerciseAttempts = new UserExerciseAttemptRepository(_context);
            Users = new UserRepository(_context);
            UserProgress = new UserProgressRepository(_context);

            // --- الإضافات الجديدة ---
            LessonContents = new LessonContentRepository(_context);
            MatchingOptions = new MatchingOptionRepository(_context);
            Badges = new BadgeRepository(_context);
            UserBadges = new UserBadgeRepository(_context);
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
