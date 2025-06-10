using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ComplicationInsuffisanceSurrenalienne
{
    public int PatientId { get; set; }

    public bool InsuffisanceSurrenalienne { get; set; }

    public int? AgeApparition { get; set; }

    public bool? Traitment { get; set; }

    public string? Specification { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
