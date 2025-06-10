using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class BilanThromobophilie
{
    public int PatientId { get; set; }

    public int ProteineS { get; set; }

    public int ProteineC { get; set; }

    public int AntiThrombineIii { get; set; }

    public int AcAntiphospholipides { get; set; }

    public bool ResistanceProtC { get; set; }

    public string? Autre { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
