using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ComplicationFoie
{
    public int PatientId { get; set; }

    public bool Hepatomegaly { get; set; }

    public bool? Fibrotest { get; set; }

    public string? Preciser { get; set; }

    public string? ExplorationHepatiqueAutre { get; set; }

    public string? PreciserExploration { get; set; }

    public bool Irmhepatique { get; set; }

    public virtual ICollection<Irmfoie> Irmfoies { get; set; } = new List<Irmfoie>();

    public virtual Patient Patient { get; set; } = null!;
}
