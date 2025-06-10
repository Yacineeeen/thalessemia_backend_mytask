using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class SttransfusionActuelle
{
    public int PatientId { get; set; }

    public DateOnly DateDerniere { get; set; }

    public int Volume { get; set; }

    public double Hb { get; set; }

    public virtual SyndromeThalassemiquePatient Patient { get; set; } = null!;
}
