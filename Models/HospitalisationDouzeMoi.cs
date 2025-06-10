using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class HospitalisationDouzeMoi
{
    public int PatientId { get; set; }

    public bool? Hospitalization { get; set; }

    public DateOnly? Date { get; set; }

    public string? Diagnostique { get; set; }

    public string? Traitement { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
