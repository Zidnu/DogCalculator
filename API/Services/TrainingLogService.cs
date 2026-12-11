
using API.CustomExceptions;
using API.Data;
using API.Dtos;
using API.Interfaces;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Services
{
    public class TrainingLogService(DataContext _repository) : ITrainingLogService
    {
        private const double MaxPuppyDistanceKm = 10.0;
        public async Task<IEnumerable<TrainingLog>> GetAll()
        {
            return await _repository.TrainingLogs.ToListAsync();
        }

        // Get trainings By ID
        public async Task<TrainingLog> GetById(int id)
        {
            var trainingLog = await _repository.TrainingLogs.FirstOrDefaultAsync(t => t.Id == id);

            if (trainingLog == null)
            {
                throw new NotFoundException($"TrainingLog {id} not found");
            }

            return trainingLog;
        }

        // Create Training
        public async Task<TrainingLog> Create(CreateTrainingLogReq requestData)
        {
            // Tehty tekoälyllä
            await EnsureDogExists(requestData.DogId);
            ValidDistance(requestData.DistanceKm);

            var date = DateTime.UtcNow;
            if (requestData.Date.HasValue)
            {
                date = requestData.Date.Value;
            }
            // Tähän asti
            var trainingLog = new TrainingLog
            {
                DistanceKm = requestData.DistanceKm,
                Date = date,
                Notes = requestData.Notes,
                DogId = requestData.DogId
            };

            await _repository.TrainingLogs.AddAsync(trainingLog);
            await _repository.SaveChangesAsync();

            return trainingLog;
        }

        public async Task<TrainingLog> Update(int id, CreateTrainingLogReq requestData)
        {
            var trainingLog = await GetById(id);

            await EnsureDogExists(requestData.DogId);
            ValidDistance(requestData.DistanceKm);

            trainingLog.DistanceKm = requestData.DistanceKm;
            trainingLog.Notes = requestData.Notes;
            trainingLog.DogId = requestData.DogId;

            if (requestData.Date.HasValue)
            {
                trainingLog.Date = requestData.Date.Value;
            }

            await _repository.SaveChangesAsync();

            return trainingLog;
        }

        public async Task Delete(int id)
        {
            var trainingLog = await GetById(id);
            
            _repository.TrainingLogs.Remove(trainingLog);

            await _repository.SaveChangesAsync();
        }

        private async Task EnsureDogExists(int dogId)
        {
            var exists = await _repository.Dogs.AnyAsync(d => d.Id == dogId);
            if (!exists)
            {
                throw new NotFoundException($"Dog {dogId} not found");
            }
        }

        private static void ValidDistance(double DistanceKm)
        {
            if (DistanceKm <= 0)
            {
                throw new InvalidException("Distance must be more than 0 km");
            }
        }
    }
}