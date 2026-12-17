using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    // Sisäänkirjautuminen
    public class LoginReq
    {
        [Required]
        public required string UserName { get; set; }
        [Required]
        public required string Password { get; set; }
    }
}