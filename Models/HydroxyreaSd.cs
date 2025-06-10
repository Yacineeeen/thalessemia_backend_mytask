using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class HydroxyreaSd
{
    public int PatientId { get; set; }

    public bool Hydroxyurea { get; set; }

    public DateOnly? Depuis { get; set; }

    public string? Indication { get; set; }

    public double? DoseHydroxyurea { get; set; }

    public bool Penicilline { get; set; }

    public bool Pneumo { get; set; }

    public DateOnly? DatePneumi { get; set; }

    public bool Meningocoque { get; set; }

    public DateOnly? Datemeningocoque { get; set; }

    public bool HaemophilusB { get; set; }

    public DateOnly? DatehaemophilusB { get; set; }

    public bool HepatitB { get; set; }

    public DateOnly? DatehepatitB { get; set; }

    public string? AutresMedicament { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
