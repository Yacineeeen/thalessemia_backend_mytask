using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Splenectomie
{
    public int PatientId { get; set; }

    public bool? Splenectomie1 { get; set; }

    public byte Age { get; set; }

    public string? Specifier { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
