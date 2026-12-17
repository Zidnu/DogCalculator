namespace API.Dtos
{
    // Palautuu rajapinnasta ulos
    // Koiran tiedot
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
        public double TotalTrainingKm { get; set; }
        public bool IsOnSickLeave { get; set; } = false;
        public string FeedingType { get; set; } = string.Empty;
        public double DailyKcal { get; set; }
        public int UserId { get; set; }
    }
}