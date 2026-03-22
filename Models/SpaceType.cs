using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReserveSpaces.Models;

[Table("SpaceTypes", Schema = "ReserveSpaces")]
public partial class SpaceType
{
    [Key]
    [Column("id")]
    public byte Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Tipo { get; set; } = null!;

    [InverseProperty("SpaceType")]
    [JsonIgnore]
    public virtual ICollection<Space> Spaces { get; set; } = new List<Space>();
}
