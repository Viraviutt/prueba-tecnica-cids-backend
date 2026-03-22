using Microsoft.EntityFrameworkCore;
using ReserveSpaces.Data;
using ReserveSpaces.Models;
using ReserveSpaces.Repositories.Interfaces;

namespace ReserveSpaces.Repositories
{
    public class ReserveRepository : IReserveRepository
    {
        private readonly AppDbContext _context;
        public ReserveRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Reserf>> GetAllReserves()
        {
            return await _context.Reserves.Include(e => e.SolicitedByNavigation).Include(e => e.Space).Include(e => e.ReserveStatus).ToListAsync();
        }
        public async Task<Reserf> GetReserveById(int id)
        {
            return await _context.Reserves.Include(e => e.SolicitedByNavigation).Include(e => e.Space).Include(e => e.ReserveStatus).FirstOrDefaultAsync(r => r.Id == id);
        }
        public async Task<Boolean> AddReserve(Reserf reserve)
        {
            await _context.Reserves.AddAsync(reserve);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Boolean> UpdateReserve(Reserf toUpdateReserve)
        {
            var updatedReserve = await _context.Reserves.FirstOrDefaultAsync(r => r.Id == toUpdateReserve.Id);
            updatedReserve = toUpdateReserve;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Boolean> DeleteReserve(int id)
        {
            var reserve = await GetReserveById(id);
            if (reserve != null)
            {
                _context.Reserves.Remove(reserve);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}