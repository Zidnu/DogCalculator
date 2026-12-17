using API.Dtos;
using API.Data;
using API.Interfaces;
using API.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    // Treeniryhmä, n:m relaatio - Dog <-> TrainingGroup
    public class TrainingGroupsController(ITrainingGroupService _trainingGroupService) : ControllerBase
    {
        // GET/api/trainingGroups
        // Hakee kaikki treeniryhmät ja niihin lisättyjen koirien id:t DTO:na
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
        // Hakee treeniryhmän id:n perusteella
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
        // Uuden treeniryhmän luominen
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
        // Lisätään olemassa oleva koira treeniryhmään
        [HttpPost("{groupId}/dogs/{dogId}")]
        public async Task<ActionResult> AddDog(int groupId, int dogId)
        {
            // Tarkistaa löytyy koiraa
            var ok = await _trainingGroupService.AddDog(groupId, dogId);
            if (!ok)
            {
                return NotFound();
            }

            return Ok();
        }

        // DELETE api/trainingGroups
        // RYHMÄN POISTO id:n perusteella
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
