namespace API.Models
{
    // Treeniryhmä, n:m relaatio
    // Yhdessä ryhmässä voi olla useita koiria
    public class TrainingGroup
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        // Kokoelma liitostaulu DogTrainingGroup kautta
        public ICollection<DogTrainingGroup> DogTrainingGroups { get; set; } = new List<DogTrainingGroup>();
    }
}