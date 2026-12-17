using API.Dtos;

namespace API.Interfaces
{
    // Rajapinta koiran päivittäiseen ruokintaan
    public interface IFeedingService
    {
        // Laskee ruokinnan koiralle, oletuksena kuluva päivä
        Task<FeedingInfoDto>FeedingForDog(int dogId, DateOnly? date = null);
    }
}