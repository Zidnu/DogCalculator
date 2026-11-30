using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    public class CreateDogReq
    {
        // Name
        [Required]
        [MinLength(1), MaxLength(80)]
        public required string Name { get; set; }

        // Age in months
        public int AgeMonths { get; set; }

        // Weight in kg
        public double WeightKg { get; set; }

        // Activity level
        public int ActivityLevel { get; set; }

        // User's ID for dog
        public int UserId { get; set; }
        public bool IsOnSickLeave { get; set; } = false;
    }
}