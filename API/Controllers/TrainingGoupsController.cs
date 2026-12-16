using API.Dtos;
using API.Data;
using API.Interfaces;
using API.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class TrainingGroupsController(ITrainingGroupService _trainingGroupService) : ControllerBase
    {
        // GET/api/trainingGroups
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainingGroupDto>>> GetAll()
        {
            var groups = await _trainingGroupService.GetAll();
            
            var dtos = groups.Select(tg => new TrainingGroupDto
            {
                Id = tg.Id,
                Name = tg.Name,
                Description = tg.Description,
                DogIds = tg.DogTrainingGroups.Select(dtg => dtg.DogId).ToList()
            });

            return Ok(dtos);
        }

        // GET api/trainingGroups/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TrainingGroupDto>> GetById(int id)
        {
            var group = await _trainingGroupService.GetById(id);
            if (group is null)
            {
                return NotFound();
            }

            return Ok(new TrainingGroupDto
            {
                Id = group.Id,
                Name = group.Name,
                Description = group.Description,
                DogIds = group.DogTrainingGroups.Select(dtg => dtg.DogId).ToList()
            });
        }

        // POST api/trainingGroups
        [HttpPost]
        public async Task<ActionResult<TrainingGroupDto>> Create(CreateTrainingGroupReq req)
        {
            var group = await _trainingGroupService.Create(req);

            return CreatedAtAction(
                nameof(GetById),
                new { id = group.Id },
                new TrainingGroupDto
                {
                    Id = group.Id,
                    Name = group.Name,
                    Description = group.Description,
                    DogIds = []
                }
            );
        }

        // POST api/trainingGroups/1/dogs/2
        [HttpPost("{groupId}/dogs/{dogId}")]
        public async Task<ActionResult> AddDog(int groupId, int dogId)
        {
            var ok = await _trainingGroupService.AddDog(groupId, dogId);
            if (!ok)
            {
                return NotFound();
            }

            return Ok();
        }

        // RYHMÄN POISTO
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _trainingGroupService.Delete(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
