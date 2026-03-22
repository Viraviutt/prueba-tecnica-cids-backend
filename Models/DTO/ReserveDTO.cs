using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReserveSpaces.Models.DTO
{
    public class readReserveDTO
    {
        public int Id { get; set; }
        public DateOnly ReserveDate { get; set; }
        public TimeOnly ReserveTimeStart { get; set; }
        public TimeOnly ReserveTimeEnd { get; set; }
        public string ReserveReason { get; set; } = null!;
        public DateOnly CreatedAt { get; set; }
        public int SolicitedBy { get; set; }
        public int SpaceId { get; set; }
        public byte ReserveStatusId { get; set; }
    }
    public class createReserveDTO
    {
        [Required]
        public DateOnly ReserveDate { get; set; }
        [Required]
        public TimeOnly ReserveTimeStart { get; set; }
        [Required]
        public TimeOnly ReserveTimeEnd { get; set; }
        [Required]
        [StringLength(255)]
        public string ReserveReason { get; set; } = null!;
        [Required]
        public int SolicitedBy { get; set; }
        [Required]
        public int SpaceId { get; set; }
        [Required]
        public byte ReserveStatusId { get; set; }
    }
}
