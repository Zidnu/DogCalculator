
namespace API.CustomExceptions
{
    // Heitetään rekisteröinnin yhteydessä mikäli uuden käyttäjän luominen epäonnistuu
    public class UserRegistrationsException : Exception
    {
        public UserRegistrationsException() { }
        public UserRegistrationsException(string message) 
            : base(message) { }
    }
}