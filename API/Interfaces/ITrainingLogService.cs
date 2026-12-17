using API.Dtos;
using API.Models;

namespace API.Interfaces
{
    // Rajapinta treenilokiin
    // haku, luonti, muokkaus, poistaminen
    public interface ITrainingLogService
    {
        // Finds all trainings
        Task<IEnumerable<TrainingLog>> GetAll();
        // Finds a training by id
        Task<TrainingLog> GetById(int id);
        // Finds all trainings by id
        Task<IEnumerable<TrainingLog>> GetByDogId(int dogId);
        // Create training
        Task<TrainingLog> Create(CreateTrainingLogReq req);
        // Update training
        Task<TrainingLog> Update(int id, CreateTrainingLogReq req);
        // Delete training
        Task Delete(int id);
    }
}