using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ComplicationHypothyroidie
{
    public int PatientId { get; set; }

    public bool Hypothyroidie { get; set; }

    public int? AgeApparitionHypothyroidie { get; set; }

    public bool? TraitementHypothyroidie { get; set; }

    public string? Specification { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
