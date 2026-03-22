using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ReserveSpaces.Models;

[Table("ManageReserves", Schema = "ReserveSpaces")]
[Index("ReserveId", Name = "UQ_OneManagementPerReserve", IsUnique = true)]
public partial class ManageReserf
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("managedBy")]
    public int ManagedBy { get; set; }

    [Column("reserveId")]
    public int ReserveId { get; set; }

    [Column("reserveStatusId")]
    public byte ReserveStatusId { get; set; }

    [Column("reason")]
    [StringLength(255)]
    [Unicode(false)]
    public string Reason { get; set; } = null!;

    [Column("managedAt", TypeName = "datetime")]
    public DateTime ManagedAt { get; set; }

    [ForeignKey("ManagedBy")]
    [InverseProperty("ManageReserves")]
    public virtual User ManagedByNavigation { get; set; } = null!;

    [ForeignKey("ReserveId")]
    [InverseProperty("ManageReserf")]
    public virtual Reserf Reserve { get; set; } = null!;

    [ForeignKey("ReserveStatusId")]
    [InverseProperty("ManageReserves")]
    public virtual ReserveStatus ReserveStatus { get; set; } = null!;
}
