namespace API.Models
{
    // 1:n relaatio Dog -> TrainingLog
    // Yhdelle koiralle voi merkata monta treeniä listaan
    public class TrainingLog
    {
        // Treenin tietorakenne
        public int Id { get; set; }
        public double DistanceKm { get; set; }
        // Oletuksena UtchNow aikaleima
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
        // Viearasavain ja navigointi koiraan
        public int DogId { get; set; }
        public Dog? Dog { get; set; }
    }

}
