using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class SdtransfusionActuelle
{
    public int PatientId { get; set; }

    public string? Type { get; set; }

    public DateOnly? DateDerniere { get; set; }

    public int? Volume { get; set; }

    public double? Hb { get; set; }

    public double? HbsAvant { get; set; }

    public double? HbsApres { get; set; }

    public virtual SyndromeDrepanocytairePatient Patient { get; set; } = null!;
}
