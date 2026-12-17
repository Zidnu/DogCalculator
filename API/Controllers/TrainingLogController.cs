using System.Data.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using API.CustomExceptions;
using API.Dtos;
using API.Interfaces;
using API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TrainingLogsController(ITrainingLogService _trainingLogService) : ControllerBase
    {
        // HAETAAN KAIKKI TREENIT
        // Muutetaan TraniningLogDto olioiksi
        // GET api/trainingLogs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainingLogDto>>> GetAll()
        {
            var trainingLog = await _trainingLogService.GetAll();
            // Modelit DTO:ksi
            var dtos = trainingLog.Select(t => new TrainingLogDto
            {
                Id = t.Id,
                DistanceKm = t.DistanceKm,
                Date = t.Date,
                Notes = t.Notes,
                DogId = t.DogId,

            });

            return Ok(dtos);        
        }

        // HAETAAN ID:LLÄ TREENI
        // GET api/trainingLogs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TrainingLogDto>> GetById(int id)
        {
            try
            {
                var trainingLog = await _trainingLogService.GetById(id);

                return Ok(new TrainingLogDto
                {
                    Id = trainingLog.Id,
                    DistanceKm = trainingLog.DistanceKm,
                    Date = trainingLog.Date,
                    Notes = trainingLog.Notes,
                    DogId = trainingLog.DogId
                });
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "TraininLog not found", detail = e.Message});
            }
        }

        // HAETAAN KOIRAN ID:LLÄ TREENI
        // Palauttaa DTO listaa
        // GET api/TrainingLogs/dog/
        [HttpGet("dog/{dogId}")]
        public async Task<ActionResult<IEnumerable<TrainingLog>>> GetAllTrainingsByDogId(int dogId)
        {
            var logs = await _trainingLogService.GetByDogId(dogId);
            var dtos = logs.Select(t => new TrainingLogDto
            {
                Id = t.Id,
                DistanceKm = t.DistanceKm,
                Date = t.Date,
                Notes = t.Notes,
                DogId = t.DogId
            });

            return Ok(dtos);
        }

        // TREENIN LUOMINEN
        // Sisältää sääntöjä: matka, sairasloma, pentu
        // -> TrainingLogService
        // POST api/trainingLogs
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<TrainingLogDto>> Create(CreateTrainingLogReq req)
        {
            try
            {
                var trainingLog = await _trainingLogService.Create(req);

                // Käytin tekoälyn apuja tässä miten rakennan järkevästi
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = trainingLog.Id},
                    new TrainingLogDto
                    {
                        Id = trainingLog.Id,
                        DistanceKm = trainingLog.DistanceKm,
                        Date = trainingLog.Date,
                        Notes = trainingLog.Notes,
                        DogId = trainingLog.DogId                        
                    }
                );
            }

            catch(InvalidException e)
            {
                return Conflict(new {title = "Training must be more than 0 km", detail = e.Message});
            }
        }

        // TREENIN MUOKKAUS
        // Käyttäjllä täytyy olla oikeus
        // PUT api/trainingLog/5
        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<TrainingLogDto>> Update(int id, CreateTrainingLogReq req)
        {
            try
            {
                // Checks rights
                var existingLog = await _trainingLogService.GetById(id);
                if (!AccessOkTrainingLog(existingLog))
                {
                    return Forbid();
                }
                var trainingLog = await _trainingLogService.Update(id, req);

                return Ok(new TrainingLogDto
                {
                    Id = trainingLog.Id,
                    DistanceKm = trainingLog.DistanceKm,
                    Date = trainingLog.Date,
                    Notes = trainingLog.Notes,
                    DogId = trainingLog.DogId
                });
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "No TrainingLogs available", detail = e.Message});
            }
            catch (InvalidException e)
            {
                return Conflict(new { title = "Invalid training log data", detail = e.Message});
            }
        }

        // TREENIN POISTO
        // Käyttäjällä täytyy olla oikeus
        // DELETE api/trainingLogs/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var existingLog = await _trainingLogService.GetById(id);
                if (!AccessOkTrainingLog(existingLog))
                {
                    return Forbid();
                }
                await _trainingLogService.Delete(id);

                return NoContent();
            }
            catch (NotFoundException e)
            {
                return NotFound (new {title = "Training Log not found!", detail = e.Message});
            }
            catch (InvalidException e)
            {
                return Conflict(new {title = "Cannot delete training Log!", detail = e.Message });
            }

        }

        // Checks Role Access
        // Onko käyttäjä admin vai omistaja
        private bool AccessOkTrainingLog(TrainingLog log)
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role == "admin")
            {
                return true;
            }

            var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (int.TryParse(sub, out var userId))
            {
                return log.Dog != null && userId == log.Dog.UserId;
            }

            return false;
        }
    }
}