namespace API.Dtos
{
    public class DogDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public DateOnly BirthDate { get; set; }
        public int AgeYears { get; set; }
        public int AgeMonths { get; set; }
        // MUISTIIN ITSELLE: string.Empty
        // -> null:n välttäminen -> Virheen välttäminen -> Alustettu oletusarvoksi merkkijono ""
        public string AgeCategory { get; set; } = string.Empty;
        public double WeightKg { get; set; }
        public int ActivityLevel { get; set; }
        public string ActivityName { get; set; } = string.Empty;
        public bool IsOnSickLeave { get; set; } = false;
        public int UserId { get; set; }
    }
}