using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    // Treenikirjauksen luominen
    public class CreateTrainingLogReq
    {
        // Treenimatka
        public double DistanceKm { get; set; }
        // Päivämäärä
        public DateTime? Date { get; set; }
        // Muistiinpanot
        public string? Notes { get; set; }
        // Koiran id
        public int DogId { get; set; }

    }
}