using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class AutreAnemiesPolytransfusee
{
    public int PatienId { get; set; }

    public string GroupePathologie { get; set; } = null!;

    public string? DiagnosticPrecis { get; set; }

    public string? Mutation { get; set; }

    public virtual ICollection<ApchelationActuelle> ApchelationActuelles { get; set; } = new List<ApchelationActuelle>();

    public virtual Apdiagnostic? Apdiagnostic { get; set; }

    public virtual Aptransfusion? Aptransfusion { get; set; }

    public virtual AptransfusionActuelle? AptransfusionActuelle { get; set; }

    public virtual Patient Patien { get; set; } = null!;
}
