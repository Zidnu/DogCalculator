using API.models;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

// Kytkeminen tietokantatauluun
public class DataContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Dog> Dogs { get; set; }
    public DbSet<TrainingLog> TrainingLogs { get; set; }

    public DbSet<TrainingGroup> TrainingGroups { get; set; }
    public DbSet<DogTrainingGroup> DogTrainingGroups { get; set; }
}