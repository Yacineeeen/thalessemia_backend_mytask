using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class HospitalisationDepuitLaDernierVisite
{
    public int HospitalisationId { get; set; }

    public int IdVisite { get; set; }

    public bool Hospitalisation { get; set; }

    public DateOnly? Date { get; set; }

    public int? DureeHospitalisation { get; set; }

    public string? LieuHospitalisation { get; set; }

    public string? Diagnostic { get; set; }

    public string? TraitementReçu { get; set; }

    public string? Evolution { get; set; }

    public virtual Visite IdVisiteNavigation { get; set; } = null!;
}
