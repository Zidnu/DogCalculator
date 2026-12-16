namespace API.Dtos
{
    public class CreateTrainingGroupReq
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
    }
}