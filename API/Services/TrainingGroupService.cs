using API.Data;
using API.Dtos;
using API.Interfaces;
using API.Models;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace API.Services
{
    // Treeniryhmien ja koiraliitosten hallinta
    public class TrainingGroupService(DataContext _repository) : ITrainingGroupService
    {
        // ITSELLE MUISTIIN 
        // Eager loading (.Include + .ThenInclude), jotta ryhmän koirat saadaan samalla kyselyllä ilman N+1-ongelmaa
        public async Task<IEnumerable<TrainingGroup>> GetAll()
        {
            return await _repository.TrainingGroups
                        .Include(tg => tg.DogTrainingGroups)
                        .ThenInclude(dtg => dtg.Dog)
                        .ToListAsync();
        }

        // Hakee treeniryhmän ja sen koirat
        public async Task<TrainingGroup?> GetById(int id)
        {
            return await _repository.TrainingGroups
                        .Include(tg => tg.DogTrainingGroups)
                        .ThenInclude(dtg => dtg.Dog)
                        .FirstOrDefaultAsync(tg => tg.Id == id);
        }

        // Uuden treeniryhmän luominen ja tallentaminen tietokantaan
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

        // Koiran liittäminen ryhmään liitostaulun kautta
        // Booleon: Palauttaa falsen, mikäli ryhmää tai koiraa ei ole olemassa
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

            // Estää toiseen kertaan liittämisen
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

        // Treeniryhmän poistaminen id:llä
        // Booleon: palauttaa falsen jos ryhmää ei löydy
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