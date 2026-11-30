using API.models;

namespace API.Models;

public class Dog
{
    public int Id { get; set; }
    public required string Name {get; set; }
    public int AgeMonths { get; set; }
    public double WeightKg { get; set; }
    public int ActivityLevel { get; set; }
    // MUISTIIN ITSELLE: string.Empty
    // -> null:n välttäminen -> Virheen välttäminen -> Alustettu oletusarvoksi merkkijono ""
    public string AgeCategory { get; set; } = string.Empty;
    public bool IsOnSickLeave { get; set; } = false;


    public int UserId { get; set; }
    public User? User {get; set; }

    // List of trainings
    public ICollection<TrainingLog> TrainingLogs { get; set ; } = [];

    
}