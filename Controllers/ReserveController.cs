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
    public class ReserveController : ControllerBase
    {
        private readonly IReserveService _reserveService;
        public ReserveController(IReserveService reserveService)
        {
            _reserveService = reserveService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllReserves()
        {
            var reserves = await _reserveService.GetAllReserves();
            return Ok(reserves);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReserveById(int id)
        {
            var reserve = await _reserveService.GetReserveById(id);
            if (reserve == null)
                return NotFound();
            return Ok(reserve);
        }
        [HttpPost]
        public async Task<IActionResult> AddReserve(createReserveDTO reserve)
        {
            var reserveToAdd = ReserveMapper.toModel(reserve);
            var res = await _reserveService.AddReserve(reserveToAdd);
            return res ? Ok(res) : BadRequest();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReserve(int id, createReserveDTO editedReserve)
        {
            var existingReserve = await _reserveService.GetReserveById(id);
            if (existingReserve is null) return NotFound();
            if (id != existingReserve.Id) return BadRequest();

            ReserveMapper.updateFromDTO(existingReserve, editedReserve);

            var res = await _reserveService.UpdateReserve(existingReserve);
            return res ? Ok(res) : BadRequest();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReserve(int id)
        {
            var existingReserve = await _reserveService.GetReserveById(id);
            if (existingReserve == null)
                return NotFound();
            var res = await _reserveService.DeleteReserve(id);
            return res ? Ok(res) : BadRequest();
        }
    }
}