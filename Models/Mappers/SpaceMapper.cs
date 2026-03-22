using ReserveSpaces.Models;
using ReserveSpaces.Models.DTO;
using System.Drawing;

namespace ReserveSpaces.Models.Mappers
{
    public static class SpaceMapper
    {
        public static readSpaceDTO toReadDTO(Space space)
        {
            return new readSpaceDTO
            {
                Id = space.Id,
                Name = space.Name,
                Capacity = space.Capacity,
                Building = space.Building,
                Floor = space.Floor,
                Equipment = space.Equipment,
                SpaceTypeId = space.SpaceTypeId,
                SpaceStatusId = space.SpaceStatusId,
            };
        }
        public static void updateFromDTO(Space existingSpace, createSpaceDTO spaceDTO)
        {
            existingSpace.Name = spaceDTO.Name;
            existingSpace.Capacity = spaceDTO.Capacity;
            existingSpace.Building = spaceDTO.Building;
            existingSpace.Floor = spaceDTO.Floor;
            existingSpace.Equipment = spaceDTO.Equipment;
            existingSpace.SpaceTypeId = spaceDTO.SpaceTypeId;
            existingSpace.SpaceStatusId = spaceDTO.SpaceStatusId;
        }
        public static Space toModel(createSpaceDTO spaceDTO)
        {
            return new Space
            {
                Name = spaceDTO.Name,
                Capacity = spaceDTO.Capacity,
                Building = spaceDTO.Building,
                Floor = spaceDTO.Floor,
                Equipment = spaceDTO.Equipment,
                SpaceTypeId = spaceDTO.SpaceTypeId,
                SpaceStatusId = spaceDTO.SpaceStatusId,
            };
        }
    }
}
