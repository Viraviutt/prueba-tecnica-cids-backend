using ReserveSpaces.Models;

namespace ReserveSpaces.Services.Interfaces
{
    public interface IReserveService
    {
        public Task<List<Reserf>> GetAllReserves();
        public Task<Reserf> GetReserveById(int id);
        public Task<Boolean> AddReserve(Reserf space);
        public Task<Boolean> UpdateReserve(Reserf space);
        public Task<Boolean> DeleteReserve(int id);

    }
}
