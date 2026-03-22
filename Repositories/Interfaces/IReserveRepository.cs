using ReserveSpaces.Models;

namespace ReserveSpaces.Repositories.Interfaces
{
    public interface IReserveRepository
    {
        public Task<List<Reserf>> GetAllReserves();
        public Task<Reserf> GetReserveById(int id);
        public Task<Boolean> AddReserve(Reserf reserf);
        public Task<Boolean> UpdateReserve(Reserf reserf);
        public Task<Boolean> DeleteReserve(int id);
    }
}
