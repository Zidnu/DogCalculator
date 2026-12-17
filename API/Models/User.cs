using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.models;

    // Käyttäjänimi pakotettuna uniikiksi tietokantaan
    [Index(nameof(UserName), IsUnique = true)]
    public class User
{
    public int Id { get; set; }
    public required string UserName { get; set; }
    // Oletuksena user
    // Ylläpitäjä admin
    public string Role { get; set; } = "user";
    // Hashattu ss
    public required string Password { get; set; }
    // 1:n relaatio
    // Käyttäjällä voi olla useita koiria
    public ICollection<Dog> Dogs { get; set; } = new List<Dog>();

    
}
