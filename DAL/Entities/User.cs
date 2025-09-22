namespace DAL.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // الإضافات الجديدة لدعم نظام التحفيز

        // 1. لتخزين إجمالي النقاط التي جمعها المستخدم
        public int TotalPoints { get; set; } = 0;

        // 2. للوصول إلى الأوسمة التي حصل عليها المستخدم
        // This is a navigation property needed by Entity Framework Core
        public ICollection<UserBadge> UserBadges { get; set; } = new List<UserBadge>();

        // 3. للوصول إلى سجلات تقدم المستخدم في الدروس
        // This is also a navigation property
        public ICollection<UserProgress> UserProgresses { get; set; } = new List<UserProgress>();
    }


}
