using ReserveSpaces.Models;

namespace ReserveSpaces.Repositories.Interfaces
{
    public interface ISpaceRepository
    {
        public Task<List<Space>> GetAllSpaces();
        public Task<Space> GetSpaceById(int id);
        public Task<Boolean> AddSpace(Space space);
        public Task<Boolean> UpdateSpace(Space space);
        public Task<Boolean> DeleteSpace(int id);
    }
}
