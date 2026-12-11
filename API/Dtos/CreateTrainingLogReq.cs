using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    public class CreateTrainingLogReq
    {
        public double DistanceKm { get; set; }
        public DateTime? Date { get; set; }
        public string? Notes { get; set; }
        public int DogId { get; set; }

    }
}