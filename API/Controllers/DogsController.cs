using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using API.CustomExceptions;
using API.Dtos;
using API.Interfaces;
using API.Models;
using API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    // ikä-/aktiivisuuslaskenta, ruokintatietojen yhdistäminen DogDto-malliin
    public class DogsController(IDogService _dogService,
                                IFeedingService _feedingService)
                                 : ControllerBase
    {

        // GET api/dogs
        //Hakee kaikki koirat
        // Täydentää jokaisen DTO:n iällä, kokonaiskilometreillä ja ruokintatiedoilla
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DogDto>>> GetAll()
        {
            var dogs = await _dogService.GetAll();

            var dtos = new List<DogDto>();

            foreach (var d in dogs)
            {
                var (years, months) = DogService.CalculateAgeYearsAndMonths(d.BirthDate);
                var totalKm = await _dogService.GetTotalTrainingKm(d.Id);
                var feeding = await _feedingService.FeedingForDog(d.Id);
            
                dtos.Add (new DogDto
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
                });
            };

            return Ok(dtos);
        }

        // GET api/dogs/5
        // Hakee yksittäisen koiran tiedot, laskee ajantasaisen ruokinnan ja treenit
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
        // Lisää uuden koiran järjestelmään 
        // Vaatii kirjautumisen
        // Varsinaiset validoinnit DogServicessä
        [HttpPost]
        [Authorize]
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
        // Päivittää koiran tiedot - Täytyy olla admin tai koiran omistaja
        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<DogDto>> Update(int id, CreateDogReq req)
        {
            try
            {
                // Tarkistaa oikeudet ennen päivittämistä
                var existingDog = await _dogService.GetById(id);
                if (!AccessOkDog(existingDog))
                {
                    return Forbid();
                }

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
        // Koiran poistaminen - Täytyy olla admin tai koiran omistaja
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                // Käyttöoikeuden tarkistaminen ennen poistamista
                var existingDog =  await _dogService.GetById(id);
                if (!AccessOkDog(existingDog))
                {
                    return Forbid();
                }

                await _dogService.Delete(id);

                return NoContent();
            }
            catch (NotFoundException e)
            {
                return NotFound(new {title = "Dog not found", detail = e.Message });
            }

            catch (InvalidException e)
            {
                return Conflict(new {title = "Cannot delete dog", detail = e.Message });
            }

            catch(Exception e)
            {
                return Problem(detail: e.Message, statusCode: StatusCodes.Status500InternalServerError);
            }

        }

        // Checks role access
        // Käyttöoikeuen tarkistaminen booleonilla: admin/omistaja
        private bool AccessOkDog(Dog dog)
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role == "admin")
            {
                return true;
            }

            var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (int.TryParse(sub, out var userId))
            {
                return userId == dog.UserId;
            }
            return false;
        }
    }

}

