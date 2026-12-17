using API.models;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

// Kytkeminen tietokantatauluun
public class DataContext(DbContextOptions options) : DbContext(options)
{
    // Käyttäjätili
    public DbSet<User> Users { get; set; }
    // Koirat 1:n suhde
    public DbSet<Dog> Dogs { get; set; }
    // Treenien kirjaukset
    // matka, päivämäärä, muistiinpanot
    public DbSet<TrainingLog> TrainingLogs { get; set; }
    // Treeniryhmä n:m relaatio
    public DbSet<TrainingGroup> TrainingGroups { get; set; }
    // Taulujen liittäminen, koirat ja treeniryhmä
    public DbSet<DogTrainingGroup> DogTrainingGroups { get; set; }
}