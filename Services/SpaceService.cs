using ReserveSpaces.Models;
using ReserveSpaces.Services.Interfaces;
using ReserveSpaces.Repositories.Interfaces;

namespace ReserveSpaces.Services
{
    public class SpaceService : ISpaceService
    {
        private readonly ISpaceRepository _context;
        public SpaceService(ISpaceRepository context)
        {
            _context = context;
        }
        public async Task<List<Space>> GetAllSpaces()
        {
            return await _context.GetAllSpaces();
        }
        public async Task<Space> GetSpaceById(int id)
        {
            return await _context.GetSpaceById(id);
        }
        public async Task<Boolean> AddSpace(Space space)
        {
            await _context.AddSpace(space);
            return true;
        }
        public async Task<Boolean> UpdateSpace(Space space)
        {
            await _context.UpdateSpace(space);
            return true;
        }
        public async Task<Boolean> DeleteSpace(int id)
        {
            var space = await GetSpaceById(id);
            if (space != null)
            {
                await _context.DeleteSpace(id);
                return true;
            }
            return false;
        }
    }
}