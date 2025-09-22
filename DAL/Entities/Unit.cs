namespace DAL.Entities
{
    public class Unit : BaseEntity
    {
        public string Title { get; set; } = null!; // "Unit 1"
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }


}
