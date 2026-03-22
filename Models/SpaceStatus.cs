using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReserveSpaces.Models;

[Table("SpaceStatus", Schema = "ReserveSpaces")]
public partial class SpaceStatus
{
    [Key]
    [Column("id")]
    public byte Id { get; set; }

    [Column("status")]
    [StringLength(50)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [InverseProperty("SpaceStatus")]
    [JsonIgnore]
    public virtual ICollection<Space> Spaces { get; set; } = new List<Space>();
}
