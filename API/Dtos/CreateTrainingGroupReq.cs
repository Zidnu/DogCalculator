namespace API.Dtos
{
    public class CreateTrainingGroupReq
    {
        // Pyyntömalli uuteen treeniryhmään
        public required string Name { get; set; }
        public string? Description { get; set; }
    }
}