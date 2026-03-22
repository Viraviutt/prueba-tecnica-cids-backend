using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ReserveSpaces.Models.DTO;
using ReserveSpaces.Services.Interfaces;
using ReserveSpaces.Utils;

namespace ReserverSpaces.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("auth/login")]
        public async Task<IActionResult> Login(LoginRequestDTO loginDTO)
        {
            var res = await _authService.Login(loginDTO.Username, loginDTO.providedPassword);
            if (res == "Usuario no encontrado" || res == "No esta autenticado.")
            {
                return Unauthorized(new { message = res });
            }
            return Ok(new { token = res });
        }
    }
}