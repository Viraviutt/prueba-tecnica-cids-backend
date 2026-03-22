using ReserveSpaces.Models;

namespace ReserveSpaces.Services.Interfaces
{
    public interface ISpaceService
    {
        public Task<List<Space>> GetAllSpaces();
        public Task<Space> GetSpaceById(int id);
        public Task<Boolean> AddSpace(Space space);
        public Task<Boolean> UpdateSpace(Space space);
        public Task<Boolean> DeleteSpace(int id);
    }
}
