using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Hydroxyuree
{
    public int PatientId { get; set; }

    public bool Hydroxyurea { get; set; }

    public double? DoseHydroxyurea { get; set; }

    public DateOnly Depuis { get; set; }

    public bool TraitementHormonale { get; set; }

    public string? TraitementHormonaleSpecification { get; set; }

    public DateOnly DepuisHormonale { get; set; }

    public string? Autres { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
