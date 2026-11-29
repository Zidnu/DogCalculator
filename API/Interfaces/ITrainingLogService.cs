using API.Dtos;
using API.Models;

namespace API.Interfaces
{
    public interface ITrainingLogService
    {
        Task<IEnumerable<TrainingLog>> GetAll();
        Task<TrainingLog> GetById(int id);
        Task<TrainingLog> Create(CreateTrainingLogReq req);
        Task<TrainingLog> Update(int id, CreateTrainingLogReq req);
        Task Delete(int id);
    }
}