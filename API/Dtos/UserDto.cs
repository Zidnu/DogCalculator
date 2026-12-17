namespace API.Dtos
{
    public class UserDto
    {
        // Käyttäjän ulostulomalli
        // Ei sisällä ss
        public int Id { get; set; }
        public required string UserName { get; set; }
        public required string Role { get; set; }
    }
}