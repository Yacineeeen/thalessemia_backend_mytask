using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class InfectionOsteomyeliteAigue
{
    public int IdInfectionOsteomyeliteAigue { get; set; }

    public int PatientId { get; set; }

    public bool OsteomyeliteAigue { get; set; }

    public int Nombre { get; set; }

    public DateOnly Date { get; set; }

    public string LieuHospitalisation { get; set; } = null!;

    public bool? ImpotenceFonctionnelle { get; set; }

    public bool? DouleurExquiseLocalisee { get; set; }

    public bool? Fievre { get; set; }

    public bool? Autre { get; set; }

    public string? PreciserAutre { get; set; }

    public string SiegeOma { get; set; } = null!;

    public int Crp { get; set; }

    public int Vs { get; set; }

    public bool? RadiographieStandard { get; set; }

    public string? ResultatRadioStandard { get; set; }

    public bool? Echographie { get; set; }

    public string? ResultatEchographie { get; set; }

    public bool? Irm { get; set; }

    public string? ResultatIrm { get; set; }

    public bool GermeIsole { get; set; }

    public string? TypeGermeIsole { get; set; }

    public bool? Hemoculture { get; set; }

    public bool? PortEntree { get; set; }

    public bool? PrelevementLocal { get; set; }

    public bool? AutreSiege { get; set; }

    public string? PrciserAutreSiege { get; set; }

    public bool? HyperhydratationPerso { get; set; }

    public bool? HyperhydratationIv { get; set; }

    public bool? AntalgiquesPalliesI { get; set; }

    public bool? AntalgiquePallierIi { get; set; }

    public bool? AntalgiquePallierIii { get; set; }

    public bool? TransfusionSimple { get; set; }

    public bool? EchangeTransfusionnel { get; set; }

    public bool? Immobilisation { get; set; }

    public string TypeAntibiotherapie { get; set; } = null!;

    public int Duree { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
