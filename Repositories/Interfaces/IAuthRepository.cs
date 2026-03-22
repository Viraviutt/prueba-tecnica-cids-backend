using ReserveSpaces.Models;

namespace ReserveSpaces.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        public Task<User> Login(string username);
    }
}
