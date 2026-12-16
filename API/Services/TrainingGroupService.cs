using API.Data;
using API.Dtos;
using API.Interfaces;
using API.Models;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace API.Services
{
    public class TrainingGroupService(DataContext _repository) : ITrainingGroupService
    {
        public async Task<IEnumerable<TrainingGroup>> GetAll()
        {
            return await _repository.TrainingGroups
                        .Include(tg => tg.DogTrainingGroups)
                        .ThenInclude(dtg => dtg.Dog)
                        .ToListAsync();
        }

        public async Task<TrainingGroup?> GetById(int id)
        {
            return await _repository.TrainingGroups
                        .Include(tg => tg.DogTrainingGroups)
                        .ThenInclude(dtg => dtg.Dog)
                        .FirstOrDefaultAsync(tg => tg.Id == id);
        }

        public async Task<TrainingGroup> Create(CreateTrainingGroupReq requestData)
        {
            var group = new TrainingGroup
            {
                Name = requestData.Name,
                Description = requestData.Description
            };

            _repository.TrainingGroups.Add(group);
            await _repository.SaveChangesAsync();
            return group;
        }

        public async Task<bool> AddDog(int groupId, int dogId)
        {
            var groupExists = await _repository
                                    .TrainingGroups
                                    .AnyAsync(tg => tg.Id == groupId);

            var dogExists = await _repository
                                    .Dogs
                                    .AnyAsync(d => d.Id == dogId);

            if (!groupExists || !dogExists) 
            return false;

            var alreadyInGroup = await _repository
                                        .DogTrainingGroups
                                        .AnyAsync(dtg => dtg.TrainingGroupId == groupId && dtg.DogId == dogId);

            if (!alreadyInGroup)
            {
                _repository.DogTrainingGroups.Add(new DogTrainingGroup
                {
                    TrainingGroupId = groupId,
                    DogId = dogId
                });

                await _repository.SaveChangesAsync();
            }

            return true;

        }

        public async Task<bool> Delete(int id)
        {
            var group = await _repository.TrainingGroups.FindAsync(id);
            if (group is null)
            {
                return false;
            }

            _repository.TrainingGroups.Remove(group);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}