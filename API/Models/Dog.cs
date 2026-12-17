using API.models;

namespace API.Models;

public class Dog
{
    // Koiran malli
    // Omistaja, treenikirjaus 1:n, treeniryhmä
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly BirthDate { get; set; }
    public double WeightKg { get; set; }
    public int ActivityLevel { get; set; }
    // Booleon koiran sairasloma
    // Ei voi kirjata uusia treenejä
    public bool IsOnSickLeave { get; set; } = false;

    // 1:n relaatio, omistaja
    public int UserId { get; set; }
    public User? User {get; set; }

    // List of trainings
    // 1:n relaatio, treeniloki
    public ICollection<TrainingLog> TrainingLogs { get; set ; } = [];
    // List of training groups
    // n:m relaatio, treeniryhmä
    public ICollection<DogTrainingGroup> DogTrainingGroups { get; set; } = new List<DogTrainingGroup>();

    
}