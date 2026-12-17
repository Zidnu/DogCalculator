using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    // Malli koiran luomiseen ja päivittämiseen
    // Vain nimi pakollinen
    public class CreateDogReq
    {
        // Name
        [Required]
        [MinLength(1), MaxLength(80)]
        public required string Name { get; set; }

        // Birth date (YYYY-MM-DD)
        public DateOnly BirthDate { get; set; }

        // Weight in kg
        public double WeightKg { get; set; }

        // Activity level (service resolves automatically)
        public int ActivityLevel { get; set; }

        // User's ID for dog
        public int UserId { get; set; }
        public bool IsOnSickLeave { get; set; } = false;
    }
}