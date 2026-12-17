
using API.CustomExceptions;
using API.Data;
using API.Dtos;
using API.Interfaces;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Services
{
    // Matka, sairausloma ja pentu säännöt
    public class TrainingLogService(DataContext _repository) : ITrainingLogService
    {
        // Pennun max km määrä
        private const double MaxPuppyDistanceKm = 10.0;
        // Hakee treenilokit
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

        // Get all trainings By Dog ID
        public async Task<IEnumerable<TrainingLog>> GetByDogId(int dogId)
        {
            return await _repository.TrainingLogs
                .Where(t => t.DogId == dogId)
                .ToListAsync();
            
        }

        // Create Training
        public async Task<TrainingLog> Create(CreateTrainingLogReq requestData)
        {

            // Tehty tekoälyllä
            // Tarkistaa onko koiraa olemassa ja säännöt
            var dog = await EnsureDogExists(requestData.DogId);
            ValidDistance(requestData.DistanceKm);
            ValidTrainingRules(dog, requestData.DistanceKm);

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

        // Update training
        // Olemasa olevalle koiralle treenilokien päivitys
        public async Task<TrainingLog> Update(int id, CreateTrainingLogReq requestData)
        {
            var trainingLog = await GetById(id);

            var dog = await EnsureDogExists(requestData.DogId);

            ValidDistance(requestData.DistanceKm);
            ValidTrainingRules(dog, requestData.DistanceKm);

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

        // Delete training
        // Poistaa treenin id:n perusteella
        public async Task Delete(int id)
        {
            var trainingLog = await GetById(id);
            
            _repository.TrainingLogs.Remove(trainingLog);

            await _repository.SaveChangesAsync();
        }

        // Varmistaa että koira on olemassa  ennen treenin kirjaamista
        private async Task<Dog> EnsureDogExists(int dogId)
        {
            var dog = await _repository.Dogs.FirstOrDefaultAsync(d => d.Id == dogId);
            if (dog == null)
            {
                throw new NotFoundException($"Dog {dogId} not found");
            }

            return dog;
        }

        // Tarkistaa treenin
        // Oltava enemmän kuin 0km
        private static void ValidDistance(double DistanceKm)
        {
            if (DistanceKm <= 0)
            {
                throw new InvalidException("Distance must be more than 0 km");
            }
        }

        // Treenin estäminen mikäli koira on sairauslomalla tai
        // Rajoittaa treenin pituutta pennulla
        private static void ValidTrainingRules(Dog dog, double distanceKm)
        {
            if (dog.IsOnSickLeave)
            {
                throw new InvalidException($"{dog.Name} is on sick leave and cannot log training!");
            }

            var ageCategory = DogService.CheckAgeCategory(dog.BirthDate);
            if (ageCategory == "Puppy" && distanceKm > MaxPuppyDistanceKm)
            {
                throw new InvalidException($"{dog.Name} is in puppy category and the limit is {MaxPuppyDistanceKm} per training!");
            }
        }
    }
}