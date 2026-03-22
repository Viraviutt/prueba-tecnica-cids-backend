using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReserveSpaces.Models;

[Table("ReserveStatus", Schema = "ReserveSpaces")]
public partial class ReserveStatus
{
    [Key]
    [Column("id")]
    public byte Id { get; set; }

    [Column("status")]
    [StringLength(50)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [InverseProperty("ReserveStatus")]
    [JsonIgnore]
    public virtual ICollection<ManageReserf> ManageReserves { get; set; } = new List<ManageReserf>();

    [InverseProperty("ReserveStatus")]
    [JsonIgnore]
    public virtual ICollection<Reserf> Reserves { get; set; } = new List<Reserf>();
}
