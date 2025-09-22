using Shared_Layer.DTOs;

namespace DAL.Entities
{
    public class Lesson : BaseEntity
    {
        public string Title { get; set; } = null!;
        public int Order { get; set; } // لترتيب الدروس داخل الوحدة

        public int UnitId { get; set; }
        public Unit Unit { get; set; } = null!;

        // مجموعة مرتبة من مكونات محتوى الدرس
        public ICollection<LessonContent> Contents { get; set; } = new List<LessonContent>();
        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    }

    public class LessonContent : BaseEntity
    {
        public int LessonId { get; set; }
        public Lesson Lesson { get; set; } = null!;

        public ContentType Type { get; set; } // نوع المحتوى
        public int Order { get; set; } // ترتيب ظهور المحتوى داخل الدرس

        public string? TextContent { get; set; } // للنصوص أو العناوين
        public string? AudioUrl { get; set; } // رابط ملف الصوت للنصوص السماعية
        public string? VideoUrl { get; set; } // رابط فيديو اليوتيوب
        public string? ImageUrl { get; set; } // رابط صورة توضيحية
    }


}
