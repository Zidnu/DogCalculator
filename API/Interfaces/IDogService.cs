using API.Dtos;
using API.Models;

namespace API.Interfaces
{
    // Rajapinta koirien hallintaan ja
    // treenikilometrien laskentaan
    public interface IDogService
    {
        Task<IEnumerable<Dog>> GetAll();
        Task<Dog> GetById(int id);
        Task<Dog> Create(CreateDogReq req);
        Task Delete(int id);
        Task<Dog> Update(int id, CreateDogReq req);
        Task<double> GetTotalTrainingKm(int dogId);
    }
}