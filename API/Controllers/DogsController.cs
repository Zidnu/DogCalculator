using API.CustomExceptions;
using API.Dtos;
using API.Interfaces;
using API.Models;
using API.Services;using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class DogsController(IDogService _dogService,
                                IFeedingService _feedingService)
                                 : ControllerBase
    {

        // GET api/dogs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DogDto>>> GetAll()
        {
            var dogs = await _dogService.GetAll();

            var dtos = dogs.Select(async d =>
            {
                var (years, months) = DogService.CalculateAgeYearsAndMonths(d.BirthDate);
                var totalKm = await _dogService.GetTotalTrainingKm(d.Id);
                var feeding = await _feedingService.FeedingForDog(d.Id);
            
                return new DogDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    BirthDate = d.BirthDate,
                    AgeYears = years,
                    AgeMonths = months,
                    AgeCategory = DogService.CheckAgeCategory(d.BirthDate),
                    WeightKg = d.WeightKg,
                    ActivityLevel = d.ActivityLevel,
                    ActivityName = DogService.CheckActivityName(d.ActivityLevel),
                    TotalTrainingKm = totalKm,
                    UserId = d.UserId,
                    IsOnSickLeave = d.IsOnSickLeave,
                    FeedingType = feeding.FeedingType,
                    DailyKcal = feeding.DailyKcal
                };
            });

            return Ok(dtos);
        }

        // GET api/dogs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DogDto>> GetById(int id)
        {
            try
            {
                var dog = await _dogService.GetById(id);
                var (years, months) = DogService.CalculateAgeYearsAndMonths(dog.BirthDate);
                var totalKm = await _dogService.GetTotalTrainingKm(dog.Id);
                var feeding = await _feedingService.FeedingForDog(id);

                return Ok(new DogDto 
                { 
                Id = dog.Id,
                Name = dog.Name,
                BirthDate = dog.BirthDate,
                AgeYears = years,
                AgeMonths = months,
                AgeCategory = DogService.CheckAgeCategory(dog.BirthDate),
                WeightKg = dog.WeightKg,
                ActivityLevel = dog.ActivityLevel,
                ActivityName = DogService.CheckActivityName(dog.ActivityLevel),
                TotalTrainingKm = totalKm,
                UserId = dog.UserId,
                IsOnSickLeave = dog.IsOnSickLeave,
                FeedingType = feeding.FeedingType,
                DailyKcal = feeding.DailyKcal
                });
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "Dog not found", detail = e.Message});
            }
        }

        // POST api/dogs
        [HttpPost]
        public async Task<ActionResult<DogDto>> Create(CreateDogReq req)
        {
            try
            {
                var dog = await _dogService.Create(req);
                var (years, months) = DogService.CalculateAgeYearsAndMonths(dog.BirthDate);
                var totalKm = await _dogService.GetTotalTrainingKm(dog.Id);
                var feeding = await _feedingService.FeedingForDog(dog.Id);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = dog.Id },
                    new DogDto
                    {
                        Id = dog.Id,
                        Name = dog.Name,
                        BirthDate = dog.BirthDate,
                        AgeYears = years,
                        AgeMonths = months,
                        AgeCategory = DogService.CheckAgeCategory(dog.BirthDate),
                        WeightKg = dog.WeightKg,
                        ActivityLevel = dog.ActivityLevel,
                        ActivityName = DogService.CheckActivityName(dog.ActivityLevel),
                        TotalTrainingKm = totalKm,
                        UserId = dog.UserId,
                        IsOnSickLeave = dog.IsOnSickLeave,
                        FeedingType = feeding.FeedingType,
                        DailyKcal = feeding.DailyKcal
                            });
            }
            catch(NotFoundException e)
            {
                return NotFound(new {title  = "user not found", detail = e.Message});
            }
            catch (InvalidException e)
            {
                return Conflict(new { title = "invalid dog data", detail = e.Message});
            }
        }

        // PUT api/dogs/5
        [HttpPut("{id}")]
        public async Task<ActionResult<DogDto>> Update(int id, CreateDogReq req)
        {
            try
            {
                var dog = await _dogService.Update(id, req);
                var (years, months) = DogService.CalculateAgeYearsAndMonths(dog.BirthDate);
                var totalkm = await _dogService.GetTotalTrainingKm(dog.Id);
                var feeding = await _feedingService.FeedingForDog(dog.Id);

                return Ok(new DogDto
                {
                    Id = dog.Id,
                    Name = dog.Name,
                    BirthDate = dog.BirthDate,
                    AgeYears = years,
                    AgeMonths = months,
                    AgeCategory = DogService.CheckAgeCategory(dog.BirthDate),
                    WeightKg = dog.WeightKg,
                    ActivityLevel = dog.ActivityLevel,
                    ActivityName = DogService.CheckActivityName(dog.ActivityLevel),
                    TotalTrainingKm = totalkm,
                    UserId = dog.UserId,
                    IsOnSickLeave = dog.IsOnSickLeave,
                    FeedingType = feeding.FeedingType,
                    DailyKcal = feeding.DailyKcal                    
                });
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "dog or user not found", detail = e.Message });
            }
            catch (InvalidException e)
            {
                return Conflict(new {title = "invalid dog data", detail = e.Message});
            }
        }

        // DELETE api/dogs/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _dogService.Delete(id);

                return NoContent();
            }
            catch (NotFoundException e)
            {
                return NotFound(new {title = "dog not found", detail = e.Message });
            }

            catch (InvalidException e)
            {
                return Conflict(new {title = "cannot delete dog", detail = e.Message });
            }

            catch(Exception e)
            {
                return Problem(detail: e.Message, statusCode: StatusCodes.Status500InternalServerError);
            }

        }
    }

}

