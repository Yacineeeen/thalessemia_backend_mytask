using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool Active { get; set; }

    public bool RecycleBin { get; set; }

    public DateTime? ActiveUntil { get; set; }

    public DateTime DateCreation { get; set; }

    public int RoleId { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string? Mobile { get; set; }

    public string? Email { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<Visite> Visites { get; set; } = new List<Visite>();
}
