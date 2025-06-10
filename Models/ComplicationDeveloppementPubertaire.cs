using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ComplicationDeveloppementPubertaire
{
    public int PatientId { get; set; }

    public string Puberte { get; set; } = null!;

    public bool? RetardCroissance { get; set; }

    public bool TraitementHormonalAuCoursSuivi { get; set; }

    public string? SpecifierTraitementHormonal { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
