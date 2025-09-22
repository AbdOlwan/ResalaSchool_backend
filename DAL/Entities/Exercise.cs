using Shared_Layer.DTOs;

namespace DAL.Entities
{
    public class Exercise : BaseEntity
    {
        public int LessonId { get; set; }
        public Lesson Lesson { get; set; } = null!;

        public ExerciseType Type { get; set; }
        public int Order { get; set; } // لترتيب التمارين داخل الدرس

        public string QuestionText { get; set; } = null!;
        public string? ImageUrl { get; set; } // لدعم الأسئلة التي تحتوي على صور

        // الإجابة الصحيحة ستُحدد بشكل مختلف حسب النوع
        // فمثلاً في الاختيار من متعدد، ستكون في ExerciseOption
        // وفي إعادة الترتيب، ستكون هي الجملة المرتبة الصحيحة
        public string? CorrectAnswerText { get; set; }

        public int Points { get; set; } = 10;

        // للاختيار من متعدد
        public ICollection<ExerciseOption> Options { get; set; } = new List<ExerciseOption>();

        // لأسئلة التوصيل (Matching)
        public ICollection<MatchingOption> MatchingOptions { get; set; } = new List<MatchingOption>();
    }



    public class MatchingOption : BaseEntity
    {
        public int ExerciseId { get; set; }
        public Exercise Exercise { get; set; } = null!;

        // العنصر في العمود الأول
        public string Premise { get; set; } = null!;
        // العنصر المطابق له في العمود الثاني
        public string CorrectResponse { get; set; } = null!;
    }

    public class UserExerciseAttempt : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int ExerciseId { get; set; }
        public Exercise Exercise { get; set; } = null!;

        public int LessonId { get; set; } // نضيفها لتسهيل الاستعلامات

        public bool IsCorrect { get; set; } // لتسجيل ما إذا كانت المحاولة صحيحة
        public DateTime AttemptedOn { get; set; } = DateTime.UtcNow;
    }
}
