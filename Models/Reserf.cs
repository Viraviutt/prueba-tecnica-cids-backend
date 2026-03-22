using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace ReserveSpaces.Models;

[Table("Reserves", Schema = "ReserveSpaces")]
public partial class Reserf
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("reserveDate")]
    public DateOnly ReserveDate { get; set; }

    [Column("reserveTimeStart")]
    public TimeOnly ReserveTimeStart { get; set; }

    [Column("reserveTimeEnd")]
    public TimeOnly ReserveTimeEnd { get; set; }

    [Column("reserveReason")]
    [StringLength(255)]
    [Unicode(false)]
    public string ReserveReason { get; set; } = null!;

    [Column("createdAt")]
    public DateOnly CreatedAt { get; set; }

    [Column("solicitedBy")]
    public int SolicitedBy { get; set; }

    [Column("spaceId")]
    public int SpaceId { get; set; }

    [Column("reserveStatusId")]
    public byte ReserveStatusId { get; set; }

    [InverseProperty("Reserve")]
    [JsonIgnore]
    public virtual ManageReserf? ManageReserf { get; set; }

    [ForeignKey("ReserveStatusId")]
    [InverseProperty("Reserves")]
    public virtual ReserveStatus ReserveStatus { get; set; } = null!;

    [ForeignKey("SolicitedBy")]
    [InverseProperty("Reserves")]
    public virtual User SolicitedByNavigation { get; set; } = null!;

    [ForeignKey("SpaceId")]
    [InverseProperty("Reserves")]
    public virtual Space Space { get; set; } = null!;
}
