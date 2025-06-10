using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class TransplantationMoelleOsseuse
{
    public int PatientId { get; set; }

    public bool? TypageHla { get; set; }

    public DateTime? TypageHladate { get; set; }

    public bool? DonneurIntraFamilialeHla { get; set; }

    public bool? MembreFamilleNonTeste { get; set; }

    public string? MembreFamilleNonTesteSpecification { get; set; }

    public bool? Gmo { get; set; }

    public DateTime? Gmodate { get; set; }

    public bool? GuerisonApresGmo { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
