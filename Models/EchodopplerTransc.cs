using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class EchodopplerTransc
{
    public int PatientId { get; set; }

    public bool EchodopplerTransc1 { get; set; }

    public bool? Edtc { get; set; }

    public DateOnly? DateEdtc { get; set; }

    public string? ResEdtc { get; set; }

    public string? PreciserStenose { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
