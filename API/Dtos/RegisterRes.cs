namespace API.Dtos
{
    public class RegisterRes
    {
        // Rekisteröinnin malli
        // Palauttaa tilin ilman ss
        public int Id { get; set; }
        public required string UserName { get; set; }
        public required string Role { get; set; }
    }
}