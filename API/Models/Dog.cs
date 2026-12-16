using API.models;

namespace API.Models;

public class Dog
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly BirthDate { get; set; }
    public double WeightKg { get; set; }
    public int ActivityLevel { get; set; }
    public bool IsOnSickLeave { get; set; } = false;


    public int UserId { get; set; }
    public User? User {get; set; }

    // List of trainings
    public ICollection<TrainingLog> TrainingLogs { get; set ; } = [];
    // List of training groups
    public ICollection<DogTrainingGroup> DogTrainingGroups { get; set; } = new List<DogTrainingGroup>();

    
}