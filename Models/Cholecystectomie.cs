using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Cholecystectomie
{
    public int PatientId { get; set; }

    public bool? Cholecystectomie1 { get; set; }

    public byte? Age { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
