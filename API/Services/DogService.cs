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

        public async Task<Dog> Create(CreateDogReq req)
        {
            // Checks dogs age before creating it
            ValidAgeMonths(req.AgeMonths);

            var userExists = await _repository.Users.AnyAsync(u => u.Id == req.UserId);
            if (!userExists)
            {
                throw new NotFoundException($"User {req.UserId} not found");
            }

            var dog = new Dog
            {
                Name = req.Name,
                AgeMonths = req.AgeMonths,
                WeightKg = req.WeightKg,
                ActivityLevel = CheckActivityLevel(req.AgeMonths, req.IsOnSickLeave),
                UserId = req.UserId,
                AgeCategory = AgeCategory(req.AgeMonths),
                IsOnSickLeave = req.IsOnSickLeave

            };

            await _repository.Dogs.AddAsync(dog);
            await _repository.SaveChangesAsync();
            return dog;
        }
        public async Task<Dog> Update(int id, CreateDogReq req)
        {
            // Checks dogs age before updating it
            ValidAgeMonths(req.AgeMonths);

            var dog = await GetById(id);

            dog.Name = req.Name;
            dog.AgeMonths = req.AgeMonths;
            dog.WeightKg = req.WeightKg;
            dog.ActivityLevel = CheckActivityLevel(req.AgeMonths, req.IsOnSickLeave);
            dog.UserId = req.UserId;
            dog.AgeCategory = AgeCategory(req.AgeMonths);
            dog.IsOnSickLeave = req.IsOnSickLeave;

            await _repository.SaveChangesAsync();
            return dog;

        }

        public async Task Delete(int id)
        {
            var dog = await GetById(id);
            _repository.Dogs.Remove(dog);
            await _repository.SaveChangesAsync();
        }

        // Dogs age category in months
        private static string AgeCategory(int ageMonths)
        {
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
        private static void ValidAgeMonths(int ageMonths)
        {
            if(ageMonths <= 0)
            {
                throw new InvalidException("Age in months cannot be negative or 0");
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
    }
}