namespace DAL.Entities
{
    public class Grade : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int PhaseId { get; set; }
        public Phase Phase { get; set; } = null!;
        public ICollection<Course> Courses { get; set; } = new List<Course>(); // مثلا الرياضيات
    }


}
