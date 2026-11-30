namespace API.Dtos
{
    public class DogDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int AgeMonths { get; set; }
        public double WeightKg { get; set; }
        public int ActivityLevel { get; set; }
        public int UserId { get; set; }
        public string AgeCategory { get; set; } = string.Empty;
        public bool IsOnSickLeave { get; set; } = false;
    }
}