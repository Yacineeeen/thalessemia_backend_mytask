using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Complication
{
    public int PatienId { get; set; }

    public bool RetardCroissance { get; set; }

    public virtual Patient Patien { get; set; } = null!;
}
