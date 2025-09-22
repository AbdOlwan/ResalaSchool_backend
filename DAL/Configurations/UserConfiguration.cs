using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace DAL.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u => u.FullName).IsRequired().HasMaxLength(150);
            builder.Property(u => u.Email).HasMaxLength(150);
            builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);
        }
    }

    public class PhaseConfiguration : IEntityTypeConfiguration<Phase>
    {
        public void Configure(EntityTypeBuilder<Phase> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(100);
        }
    }

    public class GradeConfiguration : IEntityTypeConfiguration<Grade>
    {
        public void Configure(EntityTypeBuilder<Grade> builder)
        {
            builder.HasKey(g => g.Id);
            builder.Property(g => g.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasOne(g => g.Phase)
                   .WithMany(p => p.Grades)
                   .HasForeignKey(g => g.PhaseId);
        }
    }

    public class TermConfiguration : IEntityTypeConfiguration<Term>
    {
        public void Configure(EntityTypeBuilder<Term> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Name)
                   .IsRequired()
                   .HasMaxLength(50);
        }
    }

    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.Description)
                   .HasMaxLength(500);

            builder.HasOne(c => c.Grade)
                   .WithMany(g => g.Courses)
                   .HasForeignKey(c => c.GradeId);

            builder.HasOne(c => c.Term)
                   .WithMany(t => t.Courses)
                   .HasForeignKey(c => c.TermId);

            builder.HasIndex(c => new { c.GradeId, c.TermId, c.Title })
                   .IsUnique();
        }
    }

    public class UnitConfiguration : IEntityTypeConfiguration<Unit>
    {
        public void Configure(EntityTypeBuilder<Unit> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.HasOne(u => u.Course)
                   .WithMany(c => c.Units)
                   .HasForeignKey(u => u.CourseId);
        }
    }

    public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
    {
        public void Configure(EntityTypeBuilder<Lesson> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Title).IsRequired().HasMaxLength(200);
            builder.Property(l => l.Order).IsRequired(); // تمت إضافة Order
            builder.HasOne(l => l.Unit).WithMany(u => u.Lessons).HasForeignKey(l => l.UnitId);
        }
    }

    public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
    {
        public void Configure(EntityTypeBuilder<Exercise> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.QuestionText).IsRequired().HasMaxLength(1000); // زيادة الطول
            builder.Property(e => e.Type).IsRequired();
            builder.Property(e => e.ImageUrl).HasMaxLength(500); // تمت الإضافة
            builder.Property(e => e.Points).IsRequired(); // تمت الإضافة
            builder.Property(e => e.Order).IsRequired(); // تمت الإضافة
            builder.Property(e => e.CorrectAnswerText).HasMaxLength(500); // تمت الإضافة
            builder.HasOne(e => e.Lesson).WithMany(l => l.Exercises).HasForeignKey(e => e.LessonId);
        }
    }
    public class ExerciseOptionConfiguration : IEntityTypeConfiguration<ExerciseOption>
    {
        public void Configure(EntityTypeBuilder<ExerciseOption> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Text)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.HasOne(o => o.Exercise)
                   .WithMany(e => e.Options)
                   .HasForeignKey(o => o.ExerciseId);
        }
    }

    public class UserProgressConfiguration : IEntityTypeConfiguration<UserProgress>
    {
        public void Configure(EntityTypeBuilder<UserProgress> builder)
        {
            builder.HasKey(up => up.Id);
            builder.Property(up => up.PointsEarned).IsRequired();
            builder.Property(up => up.IsCompleted).IsRequired();

            // التعديل هنا: نحدد أن هذه العلاقة مرتبطة بالخاصية UserProgresses في كلاس User
            builder.HasOne(up => up.User)
                   .WithMany(u => u.UserProgresses) // <--- التعديل هنا
                   .HasForeignKey(up => up.UserId);

            builder.HasOne(up => up.Lesson).WithMany().HasForeignKey(up => up.LessonId);
            builder.HasIndex(up => new { up.UserId, up.LessonId }).IsUnique();
        }
    }


    public class LessonContentConfiguration : IEntityTypeConfiguration<LessonContent>
    {
        public void Configure(EntityTypeBuilder<LessonContent> builder)
        {
            builder.HasKey(lc => lc.Id);
            builder.Property(lc => lc.Order).IsRequired();
            builder.Property(lc => lc.Type).IsRequired();
            builder.Property(lc => lc.TextContent).HasMaxLength(2000);
            builder.Property(lc => lc.AudioUrl).HasMaxLength(500);
            builder.Property(lc => lc.VideoUrl).HasMaxLength(500);
            builder.Property(lc => lc.ImageUrl).HasMaxLength(500);
            builder.HasOne(lc => lc.Lesson).WithMany(l => l.Contents).HasForeignKey(lc => lc.LessonId);
        }
    }


    public class MatchingOptionConfiguration : IEntityTypeConfiguration<MatchingOption>
    {
        public void Configure(EntityTypeBuilder<MatchingOption> builder)
        {
            builder.HasKey(mo => mo.Id);
            builder.Property(mo => mo.Premise).IsRequired().HasMaxLength(250);
            builder.Property(mo => mo.CorrectResponse).IsRequired().HasMaxLength(250);
            builder.HasOne(mo => mo.Exercise).WithMany(e => e.MatchingOptions).HasForeignKey(mo => mo.ExerciseId);
        }
    }


    public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Description).IsRequired().HasMaxLength(300);
            builder.Property(b => b.ImageUrl).IsRequired().HasMaxLength(500);
        }
    }



    public class UserBadgeConfiguration : IEntityTypeConfiguration<UserBadge>
    {
        public void Configure(EntityTypeBuilder<UserBadge> builder)
        {
            builder.HasKey(ub => ub.Id);

            // التعديل هنا: نحدد أن هذه العلاقة مرتبطة بالخاصية UserBadges في كلاس User
            builder.HasOne(ub => ub.User)
                   .WithMany(u => u.UserBadges) // <--- التعديل هنا
                   .HasForeignKey(ub => ub.UserId);

            builder.HasOne(ub => ub.Badge).WithMany().HasForeignKey(ub => ub.BadgeId);
            builder.HasIndex(ub => new { ub.UserId, ub.BadgeId }).IsUnique();
        }
    }


    public class UserExerciseAttemptConfiguration : IEntityTypeConfiguration<UserExerciseAttempt>
    {
        public void Configure(EntityTypeBuilder<UserExerciseAttempt> builder)
        {
            builder.HasKey(ua => ua.Id);

            // هنا نستخدم .WithMany() فارغة لأن كلاس User لا يحتوي على Collection من نوع UserExerciseAttempt
            // وهذا هو الاستخدام الصحيح لها في هذه الحالة
            builder.HasOne(ua => ua.User)
                   .WithMany()
                   .HasForeignKey(ua => ua.UserId)
                   .OnDelete(DeleteBehavior.Cascade); // يفضل تحديد سلوك الحذف

            // نفس الشيء مع Exercise
            builder.HasOne(ua => ua.Exercise)
                   .WithMany()
                   .HasForeignKey(ua => ua.ExerciseId)
                   .OnDelete(DeleteBehavior.Cascade);

            // يمكن إضافة Index لتحسين أداء الاستعلامات التي تبحث بمحاولات المستخدم
            builder.HasIndex(ua => new { ua.UserId, ua.ExerciseId, ua.LessonId });
        }
    }













}
