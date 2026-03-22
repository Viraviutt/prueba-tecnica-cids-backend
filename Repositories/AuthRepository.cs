using Microsoft.EntityFrameworkCore;
using ReserveSpaces.Data;
using ReserveSpaces.Models;
using ReserveSpaces.Repositories.Interfaces;

namespace ReserveSpaces.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;
        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<User> Login(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}