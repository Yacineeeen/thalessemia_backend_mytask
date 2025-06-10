using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ComplicationGlucidique
{
    public int PatientId { get; set; }

    public string AnomalieGlucidiqueAuCoursSuivi { get; set; } = null!;

    public int? AgeApparitionAnomaliesGlucidique { get; set; }

    public string? NecessiteMedicamentAntiDiabetique { get; set; }

    public string? EvalutionAnomalieGlucidique { get; set; }

    public string? AnomaliesGlucidiquesActuel { get; set; }

    public string? MedicamentAntidiabetiqueActuel { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
