using API.Dtos;

namespace API.Interfaces
{
    public interface IFeedingService
    {
        Task<FeedingInfoDto>FeedingForDog(int dogId, DateOnly? date = null);
    }
}