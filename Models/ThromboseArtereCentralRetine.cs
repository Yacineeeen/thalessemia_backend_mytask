using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ThromboseArtereCentralRetine
{
    public int IdThromboseArtereCentralRetine { get; set; }

    public int PatientId { get; set; }

    public bool Priapisme { get; set; }

    public int Nombre { get; set; }

    public DateOnly Date { get; set; }

    public bool? CeciteBrutale { get; set; }

    public bool? FlouVisuel { get; set; }

    public bool? Scotome { get; set; }

    public bool? Fievre { get; set; }

    public bool? Autre { get; set; }

    public string? PreciserAutre { get; set; }

    public bool Hospitalisation { get; set; }

    public string? LieuHospitalisation { get; set; }

    public bool FondOeil { get; set; }

    public string? Resultat { get; set; }

    public bool? HyperhydratationPerso { get; set; }

    public bool? HyperhydratationIv { get; set; }

    public bool? AntalgiquesPalliesI { get; set; }

    public bool? AntalgiquePallierIi { get; set; }

    public bool? AntalgiquePallierIii { get; set; }

    public bool? TransfusionSimple { get; set; }

    public bool? EchangeTransfusionnel { get; set; }

    public bool? AutreTraitement { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
