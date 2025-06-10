using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Chelation
{
    public int PatientId { get; set; }

    public bool Chelation1 { get; set; }

    public byte? Age { get; set; }

    public short? DureeTraitement { get; set; }

    public bool Chelateur12mois { get; set; }

    public double Ferritinemie12mois { get; set; }

    public bool? Desferal { get; set; }

    public bool? Exjade { get; set; }

    public bool? Difexa { get; set; }

    public bool? Ferriprox { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
