using Microsoft.EntityFrameworkCore;
using ReserveSpaces.Data;
using ReserveSpaces.Models;
using ReserveSpaces.Repositories.Interfaces;

namespace ReserveSpaces.Repositories
{
    public class SpaceRepository : ISpaceRepository
    {
        private readonly AppDbContext _context;
        public SpaceRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Space>> GetAllSpaces()
        {
            return await _context.Spaces.Include(e => e.SpaceStatus).Include(e => e.SpaceType).ToListAsync();
        }
        public async Task<Space> GetSpaceById(int id)
        {
            return await _context.Spaces.Include(e => e.SpaceStatus).Include(e => e.SpaceType).FirstOrDefaultAsync(s => s.Id == id);
        }
        public async Task<Boolean> AddSpace(Space space)
        {
            await _context.Spaces.AddAsync(space);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Boolean> UpdateSpace(Space space)
        {
            var spacex = await _context.Spaces.FirstOrDefaultAsync(s => s.Id == space.Id);
            spacex = space;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Boolean> DeleteSpace(int id)
        {
            var space = await GetSpaceById(id);
            if (space != null)
            {
                _context.Spaces.Remove(space);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}