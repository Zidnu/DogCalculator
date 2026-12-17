namespace API.Dtos
{
    // Onnistunut kirjautuminen
    // JWT token
    public class LoginRes
    {
        public required string Token { get; set; }
    }
}