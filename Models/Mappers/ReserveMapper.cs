using Microsoft.AspNetCore.Http.HttpResults;
using ReserveSpaces.Models.DTO;

namespace ReserveSpaces.Models.Mappers
{
    public class ReserveMapper
    {
        public static readReserveDTO toReadDTO(Reserf reserf)
        {
            return new readReserveDTO
            {
                Id = reserf.Id,
                ReserveDate = reserf.ReserveDate,
                ReserveTimeStart = reserf.ReserveTimeStart,
                ReserveTimeEnd = reserf.ReserveTimeEnd,
                ReserveReason = reserf.ReserveReason,
                CreatedAt = reserf.CreatedAt,
                SolicitedBy = reserf.SolicitedBy,
                SpaceId = reserf.SpaceId,
                ReserveStatusId = reserf.ReserveStatusId,
            };
        }
        public static void updateFromDTO(Reserf reserf, createReserveDTO reserfDTO)
        {
            reserf.ReserveDate = reserfDTO.ReserveDate;
            reserf.ReserveTimeStart = reserfDTO.ReserveTimeStart;
            reserf.ReserveTimeEnd = reserfDTO.ReserveTimeEnd;
            reserf.ReserveReason = reserfDTO.ReserveReason;
            reserf.SolicitedBy = reserfDTO.SolicitedBy;
            reserf.SpaceId = reserfDTO.SpaceId;
            reserf.ReserveStatusId = reserfDTO.ReserveStatusId;
        }
        public static Reserf toModel(createReserveDTO reserfDTO)
        {
            return new Reserf
            {
                ReserveDate = reserfDTO.ReserveDate,
                ReserveTimeStart = reserfDTO.ReserveTimeStart,
                ReserveTimeEnd = reserfDTO.ReserveTimeEnd,
                ReserveReason = reserfDTO.ReserveReason,
                SolicitedBy = reserfDTO.SolicitedBy,
                SpaceId = reserfDTO.SpaceId,
                ReserveStatusId = reserfDTO.ReserveStatusId,
            };
        }

    }
}
