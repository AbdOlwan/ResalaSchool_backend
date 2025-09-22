namespace DAL.Entities
{
    public class Course : BaseEntity
    {
        public string Title { get; set; } = null!; // "اللغة الإنجليزية"
        public string? Description { get; set; }

        public int GradeId { get; set; }
        public Grade Grade { get; set; } = null!;

        public int TermId { get; set; }
        public Term Term { get; set; } = null!;

        public ICollection<Unit> Units { get; set; } = new List<Unit>();
    }


}
