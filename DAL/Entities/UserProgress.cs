namespace DAL.Entities
{
    public class UserProgress : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int LessonId { get; set; }
        public Lesson Lesson { get; set; } = null!;

        // تم تعديل الاسم من Score
        public int PointsEarned { get; set; }

        public DateTime LastAttempt { get; set; } = DateTime.UtcNow;
        public bool IsCompleted { get; set; } = false; // لمعرفة ما إذا كان قد أكمل الدرس
    }


    public class Badge : BaseEntity
    {
        public string Name { get; set; } = null!; // e.g., "المثابر الصغير"
        public string Description { get; set; } = null!; // e.g., "يُمنح عند إكمال أول درس بنجاح"
        public string ImageUrl { get; set; } = null!; // رابط صورة الوسام
    }


    public class UserBadge : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int BadgeId { get; set; }
        public Badge Badge { get; set; } = null!;

        public DateTime DateEarned { get; set; } = DateTime.UtcNow;
    }

}
