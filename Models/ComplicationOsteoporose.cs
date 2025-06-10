using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ComplicationOsteoporose
{
    public int PatientId { get; set; }

    public bool Osteoporose { get; set; }

    public int? AgeApparition { get; set; }

    public bool? Traitement { get; set; }

    public string? SpecifierTraitement { get; set; }

    public string? Evolution { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
