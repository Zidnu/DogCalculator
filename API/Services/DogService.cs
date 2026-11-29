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
    

    // Find dog with id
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
                ActivityLevel = req.ActivityLevel,
                UserId = req.UserId

            };

            await _repository.Dogs.AddAsync(dog);
            await _repository.SaveChangesAsync();
            return dog;
        }
        public async Task<Dog> Update(int id, CreateDogReq req)
        {
            var dog = await GetById(id);

            dog.Name = req.Name;
            dog.AgeMonths = req.AgeMonths;
            dog.WeightKg = req.WeightKg;
            dog.ActivityLevel = req.ActivityLevel;
            dog.UserId = req.UserId;

            await _repository.SaveChangesAsync();
            return dog;

        }

        public async Task Delete(int id)
        {
            var dog = await GetById(id);
            _repository.Dogs.Remove(dog);
            await _repository.SaveChangesAsync();
        }
    }
}