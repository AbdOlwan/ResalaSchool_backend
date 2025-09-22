namespace DAL.Entities
{
    public class Phase : BaseEntity
    {
        public string Name { get; set; } = null!;
        public ICollection<Grade> Grades { get; set; } = new List<Grade>(); // مثلا الصف الثاني الابتدائي
    }


}
