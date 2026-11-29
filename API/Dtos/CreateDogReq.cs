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
        [Range(0, 300)]
        public int AgeMonths { get; set; }

        // Weight in kg
        [Range(0.5, 80)]
        public double WeightKg { get; set; }

        // Activity level
        [Required]
        [MinLength(1), MaxLength(100)]
        public required string ActivityLevel { get; set; }

        // User's ID for dog
        [Range (1, int.MaxValue)]
        public int UserId { get; set; }
    }
}