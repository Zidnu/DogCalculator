namespace API.Dtos
{
    public class TrainingLogDto
    {
        // Rajapinnasta ulos palautettava treeniloki
        public int Id { get; set; }
        public double DistanceKm { get; set; }
        public DateTime Date { get; set; }
        public string? Notes { get; set; }
        public int DogId { get; set; }
    }
}