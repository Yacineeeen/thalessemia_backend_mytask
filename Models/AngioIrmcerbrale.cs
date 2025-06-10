using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class AngioIrmcerbrale
{
    public int PatientId { get; set; }

    public bool AngioIrmcerbrale1 { get; set; }

    public DateOnly? DateIrm { get; set; }

    public bool? SansAnomalies { get; set; }

    public bool? Infarctus { get; set; }

    public string? PreciserInfarctus { get; set; }

    public bool? Stenose { get; set; }

    public string? PreciserStenose { get; set; }

    public bool? MoyaMoya { get; set; }

    public bool? Autre { get; set; }

    public string? Text { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
