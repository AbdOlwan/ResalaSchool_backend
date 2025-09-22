namespace DAL.Entities
{
    public class ExerciseOption : BaseEntity
    {
        public int ExerciseId { get; set; }
        public Exercise Exercise { get; set; } = null!;
        public string Text { get; set; } = null!;
        public bool IsCorrect { get; set; }
    }
}
