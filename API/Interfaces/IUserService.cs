using API.models;

namespace API.Interfaces
{
    // Rajapinta käyttäjätietoihin
    // Haku, rekisteröinti, kirjautiminen, poistaminen
    public interface IUserService
    {
        Task<User?> GetByUserName (string username);
        Task<User> Register (string username, string password);
        Task<string> Login (string username, string password);
        Task<IEnumerable<User>> GetAll ();
        Task Delete (int id);
    }
}