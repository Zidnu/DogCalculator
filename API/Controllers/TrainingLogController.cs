using System.Data.Common;
using API.CustomExceptions;
using API.Dtos;
using API.Interfaces;
using API.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TrainingLogsController(ITrainingLogService _trainingLogService) : ControllerBase
    {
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

        // POST api/trainingLogs
        [HttpPost]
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

        // PUT api/trainingLog/5
        [HttpPut("{id}")]
        public async Task<ActionResult<TrainingLogDto>> Update(int id, CreateTrainingLogReq req)
        {
            try
            {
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

        // DELETE api/trainingLogs/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _trainingLogService.Delete(id);

                return NoContent();
            }
            catch (NotFoundException e)
            {
                return NotFound (new {title = "TrainingLog not found", detail = e.Message});
            }
        }
    }
}