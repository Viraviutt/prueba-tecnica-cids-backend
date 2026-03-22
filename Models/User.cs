using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReserveSpaces.Models;

[Table("Users", Schema = "ReserveSpaces")]
[Index("Email", Name = "UQ_User_Email", IsUnique = true)]
public partial class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column("fullname")]
    [StringLength(50)]
    [Unicode(false)]
    public string Fullname { get; set; } = null!;

    [Column("email")]
    [StringLength(100)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [Column("passwordHash")]
    [StringLength(255)]
    [Unicode(false)]
    public string PasswordHash { get; set; } = null!;

    [Column("rolId")]
    public byte RolId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [InverseProperty("ManagedByNavigation")]
    [JsonIgnore]
    public virtual ICollection<ManageReserf> ManageReserves { get; set; } = new List<ManageReserf>();

    [InverseProperty("SolicitedByNavigation")]
    [JsonIgnore]
    public virtual ICollection<Reserf> Reserves { get; set; } = new List<Reserf>();

    [ForeignKey("RolId")]
    [InverseProperty("Users")]
    public virtual Role Rol { get; set; } = null!;
}
