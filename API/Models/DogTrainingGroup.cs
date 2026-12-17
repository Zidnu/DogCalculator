using Microsoft.EntityFrameworkCore;

namespace API.Models
{
    // Liitostaulu Dog- ja TrainingGroup, n:m relaatio
    // Estää saman koiran laittamisen samaan ryhmään kahteen kertaan
    [Index(nameof(DogId), nameof(TrainingGroupId), IsUnique = true)]
    public class DogTrainingGroup
    {        
        public int Id { get; set; }
        public int DogId { get; set; }
        public Dog? Dog { get; set; }
        public int TrainingGroupId { get; set; }
        public TrainingGroup? TrainingGroup { get; set; }

    }
}
