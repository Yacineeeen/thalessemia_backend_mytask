using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Transfusion
{
    public int PatientId { get; set; }

    public short? AgePremiereTransfusion { get; set; }

    public int? NbrTansfusionTotal { get; set; }

    public bool Transfusion12mois { get; set; }

    public int? NbrTransfusion12mois { get; set; }

    public double? AvgVolumeTransfusion12mois { get; set; }

    public bool? Cg { get; set; }

    public string? DernierRai { get; set; }

    public string? SpecificationDernierRai { get; set; }

    public bool? ReactionTransfusion { get; set; }

    public string? SpecificationReactionTransfusion { get; set; }

    public virtual SyndromeThalassemiquePatient Patient { get; set; } = null!;
}
