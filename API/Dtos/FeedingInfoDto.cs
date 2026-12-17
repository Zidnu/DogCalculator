namespace API.Dtos
{
    // Feeding info
    // Ruokinnan laskenta
    public class FeedingInfoDto
    {
        // Type of feeding
        public string FeedingType { get; set; } = string.Empty;
        // Training day booleon
        public bool IsTrainingDay { get; set; }
        // Daily calories
        public double DailyKcal { get; set; }
    }
}