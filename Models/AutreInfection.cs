using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class AutreInfection
{
    public int PatientId { get; set; }

    public bool AutreInfection1 { get; set; }

    public string? Preciser { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
