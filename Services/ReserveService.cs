using ReserveSpaces.Models;
using ReserveSpaces.Services.Interfaces;
using ReserveSpaces.Repositories.Interfaces;

namespace ReserveSpaces.Services
{
    public class ReserveService : IReserveService
    {
        private readonly IReserveRepository _context;
        public ReserveService(IReserveRepository context)
        {
            _context = context;
        }
        public async Task<List<Reserf>> GetAllReserves()
        {
            return await _context.GetAllReserves();
        }
        public async Task<Reserf> GetReserveById(int id)
        {
            return await _context.GetReserveById(id);
        }
        public async Task<Boolean> AddReserve(Reserf reserve)
        {
            await _context.AddReserve(reserve);
            return true;
        }
        public async Task<Boolean> UpdateReserve(Reserf reserve)
        {
            await _context.UpdateReserve(reserve);
            return true;
        }
        public async Task<Boolean> DeleteReserve(int id)
        {
            var reserve = await GetReserveById(id);
            if (reserve != null)
            {
                await _context.DeleteReserve(id);
                return true;
            }
            return false;
        }
    }
}