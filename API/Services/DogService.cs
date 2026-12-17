using API.CustomExceptions;
using API.Data;
using API.Dtos;
using API.Interfaces;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Services
{
    public class DogService(DataContext _repository) : IDogService
    {
        // Finds all dogs
        public async Task<IEnumerable<Dog>> GetAll()
        {
            return await _repository.Dogs.ToListAsync();
        }
    

    // Finds dog with id
    public async Task<Dog> GetById(int id)
        {
            var dog = await _repository.Dogs.FirstOrDefaultAsync(d => d.Id == id);
            if (dog == null)
            {
                throw new NotFoundException($"Dog {id} not found");
            }
            return dog;
        }

        // Luo uuden koiran
        // Tarkistaa syntymäpäivän ja omistajan olemassaolon
        public async Task<Dog> Create(CreateDogReq req)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            // Checks dogs age before creating it
            ValidBirthDate(req.BirthDate, today);

            var userExists = await _repository.Users.AnyAsync(u => u.Id == req.UserId);
            if (!userExists)
            {
                throw new NotFoundException($"User {req.UserId} not found");
            }

            var totalMonths = CalculateAgeMonths(req.BirthDate, today);

            var dog = new Dog
            {
                Name = req.Name,
                BirthDate = req.BirthDate,
                WeightKg = req.WeightKg,
                ActivityLevel = CheckActivityLevel(totalMonths, req.IsOnSickLeave),
                UserId = req.UserId,
                IsOnSickLeave = req.IsOnSickLeave

            };

            await _repository.Dogs.AddAsync(dog);
            await _repository.SaveChangesAsync();
            return dog;
        }

        // Koiran tietojen päivittäminen
        // Estää ikäluokan vahingot
        public async Task<Dog> Update(int id, CreateDogReq req)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            // Checks dogs age before updating it
            ValidBirthDate(req.BirthDate, today);

            var dog = await GetById(id);
            var totalMonths = CalculateAgeMonths(req.BirthDate, today);

            var oldActicityLevelCategory = CheckAgeCategory(dog.BirthDate, today);
            var newActivityLevelCategory = CheckAgeCategory(req.BirthDate, today);

            if (oldActicityLevelCategory != newActivityLevelCategory)
            {
                throw new InvalidException 
                ($"Cannot change dog's age category from {oldActicityLevelCategory} to {newActivityLevelCategory}. Check dog's birthday!");
            }

            dog.Name = req.Name;
            dog.BirthDate = req.BirthDate;
            dog.WeightKg = req.WeightKg;
            dog.ActivityLevel = CheckActivityLevel(totalMonths, req.IsOnSickLeave);
            dog.UserId = req.UserId;
            dog.IsOnSickLeave = req.IsOnSickLeave;

            await _repository.SaveChangesAsync();
            return dog;

        }

        // Laskee koiran treenilokien yhteiskm 
        // Palauttaa 0.0, jos ei ole mtn
        public async Task<double> GetTotalTrainingKm(int dogId)
        {
            return await _repository.TrainingLogs
            .Where(t => t.DogId == dogId)
            .SumAsync(t => (double?)t.DistanceKm) ?? 0.0;
        }

        // Poistaa koiran id:n perusteella
        public async Task Delete(int id)
        {
            var dog = await GetById(id);
            _repository.Dogs.Remove(dog);
            await _repository.SaveChangesAsync();
        }

        // Laskee koiran iän kuukausina
        public static int CalculateAgeMonths(DateOnly birthDate, DateOnly? asOfDate = null)
        {
            var today = asOfDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var months = (today.Year - birthDate.Year) * 12 + (today.Month - birthDate.Month);

            if (today.Day < birthDate.Day)
            {
                months--;
            }

            return Math.Max(0, months);
        }


        // Muuttaa kuukaudet vuosiksi ja kuukausiksi
        public static (int Years, int Months) CalculateAgeYearsAndMonths(DateOnly birthDate, DateOnly? asOfDate = null)
        {
            var totalMonths = CalculateAgeMonths(birthDate, asOfDate);

            return (totalMonths / 12, totalMonths % 12);
        }


        // Checks dogs category in months
        // Jakaa koirat luokkiin kuukausien perusteella
        public static string CheckAgeCategory(DateOnly birthDate, DateOnly? asOfDate = null)
        {
            var ageMonths = CalculateAgeMonths(birthDate, asOfDate);

            if (ageMonths < 12)
            {
                return "Puppy";
            }
            if (ageMonths < 24)
            {
                return "Junior";
            }
            if (ageMonths < 96)
            {
                return "Adult";
            }
            return "Senior";
        }

        // ITSELLE MUISTIIN: static void vs async Task
        // -> static void: Tapahtuu heti muistissa ilman odottamista
        // -> async Task: Tekee kyselyn tietokantaan, mikä vie aikaa -> Odotetaan await:lla
        // Checks dogs age
        // Estää syntymäpäivän laittamisen tulevaisuuteen
        private static void ValidBirthDate(DateOnly birthDate, DateOnly today)
        {
            if(birthDate > today)
            {
                throw new InvalidException("BirthDate cannot be in the future!");
            }
        }

        // Checks dogs activity level
        // 1 = Puppy, not in training
        // 2 = Is on sick leave
        // 3 = In training
        // 4 = Senior, lightened training
        private static int CheckActivityLevel(int AgeMonths, bool isOnSickLeave = false)
        {
            if (isOnSickLeave)
            {
                return 2;
            }
            if (AgeMonths < 12)
            {
                return 1;
            }
            if (AgeMonths >= 96)
            {
                return 4;
            }
            return 3;
        }

        // Selitteet aktiivisuustasoille
        public static string CheckActivityName(int ActivityLevel) => ActivityLevel switch
        {
            1 => "Puppy not in training",
            2 => "On sick leave",
            3 => "In training",
            4 => "Senior, lightened training",
            _ => "Unknown"
        };
    }
}