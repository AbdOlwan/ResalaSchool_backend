namespace Shared_Layer.DTOs
{
    public class PhaseDto
    {
        public int Id { get; set; } // Guid -> int
        public string Name { get; set; } = string.Empty;
    }

    public class GradeDto
    {
        public int Id { get; set; } // Guid -> int
        public string Name { get; set; } = string.Empty;
    }

    public class TermDto
    {
        public int Id { get; set; } // Guid -> int
        public int GradeId { get; set; } // لإظهار الترم بناءً على المرحلة المختارة
        public string Name { get; set; } = string.Empty;
    }

    // DTOs for Courses, Units, and Lessons
    public class CourseDto
    {
        public int Id { get; set; } // Guid -> int
        public string Title { get; set; } = string.Empty;
        public string GradeName { get; set; } = string.Empty;
        public string TermName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class UnitDto
    {
        public int Id { get; set; } // Guid -> int
        public string Title { get; set; } = string.Empty;
    }

    public class LessonDto
    {
        public int Id { get; set; } // Guid -> int
        public string Title { get; set; } = string.Empty;
        public int ExerciseCount { get; set; }
        public int UserScore { get; set; } // To show user progress on this lesson
    }

    public class LessonContentDto
    {
        public int Id { get; set; } // Guid -> int
        public string Type { get; set; } = string.Empty; // "Header", "Paragraph", "Video", etc.
        public int Order { get; set; }
        public string? TextContent { get; set; }
        public string? AudioUrl { get; set; }
        public string? VideoUrl { get; set; }
        public string? ImageUrl { get; set; }
    }

    public enum ContentType
    {
        Header,         // عنوان فرعي داخل الدرس
        Paragraph,      // فقرة نصية
        TextWithAudio,  // نص مع زر استماع
        Video,          // فيديو مضمن
        Image           // صورة توضيحية
    }

    // قم بتعديل LessonDetailDto ليحتوي على المحتوى
    public class LessonDetailDto : LessonDto
    {
        public List<LessonContentDto> Contents { get; set; } = new(); // الإضافة الجديدة
        public List<ExerciseDto> Exercises { get; set; } = new();
    }


    // DTOs for Exercises and Answers
    public class ExerciseDto
    {
        public int Id { get; set; } // Guid -> int
        public string QuestionText { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // "MultipleChoice", "FillInBlank"
        public List<ExerciseOptionDto> Options { get; set; } = new(); // Only for MultipleChoice
    }

    public class ExerciseOptionDto
    {
        public int Id { get; set; } // Guid -> int
        public string Text { get; set; } = string.Empty;
        // DO NOT INCLUDE IsCorrect here for security reasons.
    }

    public enum ExerciseType
    {
        MultipleChoice,  // اختيار من متعدد
        FillInBlank,     // املأ الفراغ
        Reorder,         // إعادة ترتيب
        Matching,        // توصيل
        Listening        // استماع (مستقبلاً)
    }


    // DTO for submitting an answer
    public class SubmitAnswerDto
    {
        public int ExerciseId { get; set; } // Guid -> int
        public int? SelectedOptionId { get; set; } // Guid? -> int?
        public string? AnswerText { get; set; } // For FillInBlank, etc.
    }

    // DTO for the result of an answer submission
    public class AnswerResultDto
    {
        public bool IsCorrect { get; set; }
        public int? CorrectOptionId { get; set; } // Guid? -> int?
        public int PointsAwarded { get; set; } // تم تعديل الاسم
        public BadgeDto? NewBadgeEarned { get; set; } // لإعلام الواجهة لو فاز بوسام جديد
    }



    // DTOs for User Management
    public class UserDto
    {
        public int Id { get; set; } // Guid -> int
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // تم تعديل الاسم من TotalScore
        public int TotalPoints { get; set; }

        // الإضافة الجديدة
        public List<BadgeDto> EarnedBadges { get; set; } = new();
    }

    public class UserProgressDto
    {
        public int LessonId { get; set; } // Guid -> int
        public string LessonTitle { get; set; } = string.Empty;
        public int PointsEarned { get; set; }
        public bool IsCompleted { get; set; }
    }

    // DTO to represent a user's overall dashboard/summary
    public class UserDashboardDto
    {
        public int TotalPoints { get; set; }
        public int CompletedLessonsCount { get; set; }
        public int InProgressLessonsCount { get; set; }

        // You can add more summary data here, like recent achievements
        // public List<BadgeDto> RecentBadges { get; set; } = new();
    }

    public class BadgeDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime DateEarned { get; set; }
    }

    public class RegisterUserDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}