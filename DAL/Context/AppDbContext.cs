// DAL/Context/AppDbContext.cs

using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Phase> Phases { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Term> Terms { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<UserExerciseAttempt> UserExerciseAttempts { get; set; }
        public DbSet<ExerciseOption> ExerciseOptions { get; set; }
        public DbSet<UserProgress> UserProgress { get; set; }

        // --- الإضافات الجديدة ---
        public DbSet<LessonContent> LessonContents { get; set; }
        public DbSet<MatchingOption> MatchingOptions { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<UserBadge> UserBadges { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // سيقوم بتطبيق كل ملفات Configuration الموجودة في المشروع تلقائياً
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}