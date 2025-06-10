using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class EvaluationRendement
{
    public int PatientId { get; set; }

    public bool Evaluation { get; set; }

    public string? EvaluationTxt { get; set; }

    public string Rendement { get; set; } = null!;

    public bool Osteonecrose { get; set; }

    public DateOnly? DateApparition { get; set; }

    public string? Siege { get; set; }

    public string? Stade { get; set; }

    public bool Symptomatique { get; set; }

    public bool RadioStandard { get; set; }

    public string? TxtRadio { get; set; }

    public bool IrmArticulation { get; set; }

    public string? TxtIrm { get; set; }

    public bool TraitementChirurgical { get; set; }

    public DateOnly? DateTraitement { get; set; }

    public string? TxtTritement { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
