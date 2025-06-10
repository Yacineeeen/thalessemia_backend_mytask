using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class FacteursRisqueAvc
{
    public int PatientId { get; set; }

    public bool Avcfs { get; set; }

    public bool Atcd { get; set; }

    public DateOnly? DateAtcd { get; set; }

    public bool Atcdsta { get; set; }

    public DateOnly? DateSta { get; set; }

    public bool Atcdait { get; set; }

    public DateOnly? DateAit { get; set; }

    public bool Atcdpriapisme { get; set; }

    public DateOnly? DatePriapisme { get; set; }

    public bool DisparitionRapideavant1ans { get; set; }

    public bool EpisodeAnemie { get; set; }

    public DateOnly? DateEposodeAn { get; set; }

    public bool DimonutionRendement { get; set; }

    public int? Depuis { get; set; }

    public bool HbBase { get; set; }

    public bool Gb { get; set; }

    public bool Pnn { get; set; }

    public bool Hbf { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
