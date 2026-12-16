namespace API.Models
{
    public class TrainingGroup
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public ICollection<DogTrainingGroup> DogTrainingGroups { get; set; } = new List<DogTrainingGroup>();
    }
}