using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReserveSpaces.Models;

[Table("Roles", Schema = "ReserveSpaces")]
public partial class Role
{
    [Key]
    [Column("id")]
    public byte Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Rol { get; set; } = null!;

    [InverseProperty("Rol")]
    [JsonIgnore]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
