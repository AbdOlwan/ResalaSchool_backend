namespace DAL.Entities
{
    public class Term : BaseEntity
    {
        public string Name { get; set; } = null!;  // "الترم الأول"
        public int GradeId { get; set; }
        public Grade Grade { get; set; } = null!;
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }


}
