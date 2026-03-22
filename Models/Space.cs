using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReserveSpaces.Models;

[Table("Spaces", Schema = "ReserveSpaces")]
public partial class Space
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column("capacity")]
    public int Capacity { get; set; }

    [Column("building")]
    [StringLength(50)]
    [Unicode(false)]
    public string Building { get; set; } = null!;

    [Column("floor")]
    public int Floor { get; set; }

    [Column("equipment")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Equipment { get; set; }

    [Column("spaceTypeId")]
    public byte SpaceTypeId { get; set; }

    [Column("spaceStatusId")]
    public byte SpaceStatusId { get; set; }

    [InverseProperty("Space")]
    [JsonIgnore]
    public virtual ICollection<Reserf> Reserves { get; set; } = new List<Reserf>();

    [ForeignKey("SpaceStatusId")]
    [InverseProperty("Spaces")]
    public virtual SpaceStatus SpaceStatus { get; set; } = null!;

    [ForeignKey("SpaceTypeId")]
    [InverseProperty("Spaces")]
    public virtual SpaceType SpaceType { get; set; } = null!;
}
