using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class SyndromeThalassemiquePatient
{
    public int PatienId { get; set; }

    public bool BetaThalassemieDependante { get; set; }

    public bool BetaZeroThalassemie { get; set; }

    public string? Mutation { get; set; }

    public virtual Patient Patien { get; set; } = null!;

    public virtual ICollection<StchelationActuelle> StchelationActuelles { get; set; } = new List<StchelationActuelle>();

    public virtual Stdiagnostic? Stdiagnostic { get; set; }

    public virtual SttransfusionActuelle? SttransfusionActuelle { get; set; }

    public virtual Transfusion? Transfusion { get; set; }
}
