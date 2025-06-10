using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ThromboseRenale
{
    public int IdThromboseRetine { get; set; }

    public int PatientId { get; set; }

    public bool ThromboseRenale1 { get; set; }

    public int Nombre { get; set; }

    public DateOnly Date { get; set; }

    public bool? DouleursAbdominales { get; set; }

    public bool? HematurieMacroscopique { get; set; }

    public bool? HematurieMicroscopique { get; set; }

    public bool? DouleursLombaires { get; set; }

    public bool? Hta { get; set; }

    public bool? OligoAnurie { get; set; }

    public bool? GrosRein { get; set; }

    public bool? InsuffisanceRenale { get; set; }

    public bool? Autre { get; set; }

    public string? PreciserAutre { get; set; }

    public double Uree { get; set; }

    public double Ceatinemie { get; set; }

    public bool Hospitalisation { get; set; }

    public string? Lieu { get; set; }

    public bool EchodopplerRenale { get; set; }

    public string? Preciser { get; set; }

    public bool? HyperhydratationPerso { get; set; }

    public bool? HyperhydratationIv { get; set; }

    public bool? AntalgiquesPalliesI { get; set; }

    public bool? AntalgiquePallierIi { get; set; }

    public bool? AntalgiquePallierIii { get; set; }

    public bool? TransfusionSimple { get; set; }

    public bool? EchangeTransfusionnel { get; set; }

    public bool? EpurationExtraRentale { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
