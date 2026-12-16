namespace API.Dtos
{
    public class TrainingGroupDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public List<int> DogIds { get; set; } = [];
    }
}