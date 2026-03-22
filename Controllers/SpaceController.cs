using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReserveSpaces.Models.DTO;
using ReserveSpaces.Models.Mappers;
using ReserveSpaces.Services.Interfaces;

namespace ReserveSpaces.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class SpaceController : ControllerBase
    {
        private readonly ISpaceService _spaceService;
        public SpaceController(ISpaceService spaceService)
        {
            _spaceService = spaceService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllSpaces()
        {
            var spaces = await _spaceService.GetAllSpaces();
            return Ok(spaces);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSpaceById(int id)
        {
            var space = await _spaceService.GetSpaceById(id);
            if (space == null)
                return NotFound();
            return Ok(space);
        }
        [HttpPost]
        public async Task<IActionResult> AddSpace(createSpaceDTO space)
        {
            var spaceToAdd = SpaceMapper.toModel(space);
            var res = await _spaceService.AddSpace(spaceToAdd);
            return res ? Ok(res) : BadRequest();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSpace(int id, createSpaceDTO editedSpace)
        {
            var existingSpace = await _spaceService.GetSpaceById(id);
            if (existingSpace is null) return NotFound();
            if (id != existingSpace.Id) return BadRequest();

            SpaceMapper.updateFromDTO(existingSpace, editedSpace);

            var res = await _spaceService.UpdateSpace(existingSpace);
            return res ? Ok(res) : BadRequest();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSpace(int id)
        {
            var existingSpace = await _spaceService.GetSpaceById(id);
            if (existingSpace == null)
                return NotFound();
            var res = await _spaceService.DeleteSpace(id);
            return res ? Ok(res) : BadRequest();
        }
    }
}