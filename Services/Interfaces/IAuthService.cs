using ReserveSpaces.Models;
using ReserveSpaces.Models.DTO;

namespace ReserveSpaces.Services.Interfaces
{
    public interface IAuthService
    {
        public Task<string> Login(string loggUser, string userPassword);
        public string GenerateJwtToken(User user);
    }
}
