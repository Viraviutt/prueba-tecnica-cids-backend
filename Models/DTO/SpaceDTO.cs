using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReserveSpaces.Models.DTO
{
    public class readSpaceDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }
        public string Building { get; set; } = null!;
        public int Floor { get; set; }
        public string? Equipment { get; set; }
        public byte SpaceTypeId { get; set; }
        public byte SpaceStatusId { get; set; }
    }
    public class createSpaceDTO
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;
        [Required]
        public int Capacity { get; set; }
        [Required]
        [StringLength(50)]
        public string Building { get; set; } = null!;
        [Required]
        public int Floor { get; set; }
        [StringLength(255)]
        public string? Equipment { get; set; }
        [Required]
        public byte SpaceTypeId { get; set; }
        [Required]
        public byte SpaceStatusId { get; set; }
    }
}
