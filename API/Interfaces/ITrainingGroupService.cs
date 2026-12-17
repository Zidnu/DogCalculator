using API.Dtos;
using API.Models;

namespace API.Interfaces
{
    // Rajapinta treeniryhmien hallintaan, n:m ralaatio - koira
    public interface ITrainingGroupService
    {
        Task<IEnumerable<TrainingGroup>> GetAll();
        Task<TrainingGroup?> GetById(int id);
        Task<TrainingGroup> Create(CreateTrainingGroupReq requestData);
        Task<bool> AddDog(int groupId, int dogId); 
        Task<bool> Delete(int id);
    }
}