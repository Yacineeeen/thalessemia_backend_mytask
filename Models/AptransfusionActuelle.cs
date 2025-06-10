using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class AptransfusionActuelle
{
    public int PatientId { get; set; }

    public DateOnly DateDerniere { get; set; }

    public int Volume { get; set; }

    public double Hb { get; set; }

    public virtual AutreAnemiesPolytransfusee Patient { get; set; } = null!;
}
