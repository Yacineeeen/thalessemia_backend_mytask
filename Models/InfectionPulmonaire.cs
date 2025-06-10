using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class InfectionPulmonaire
{
    public int IdInfectionPulmonaire { get; set; }

    public int PatientId { get; set; }

    public bool Pulmonaire { get; set; }

    public int Nombre { get; set; }

    public DateOnly Date { get; set; }

    public string LieuHospitalisation { get; set; } = null!;

    public bool? Dyspnee { get; set; }

    public bool? DouleurThoraciques { get; set; }

    public bool? Fievre { get; set; }

    public bool? FoyerRadiologique { get; set; }

    public bool? Desaturation { get; set; }

    public bool? Autre { get; set; }

    public string? PreciserAutre { get; set; }

    public int SaO2 { get; set; }

    public bool GermeIsole { get; set; }

    public string? TypeGermeIsole { get; set; }

    public string? Siege { get; set; }

    public bool? HyperhydratationPerso { get; set; }

    public bool? HyperhydratationIv { get; set; }

    public bool? AntalgiquesPalliesI { get; set; }

    public bool? AntalgiquePallierIi { get; set; }

    public bool? AntalgiquePallierIii { get; set; }

    public bool? TransfusionSimple { get; set; }

    public bool? EchangeTransfusionnel { get; set; }

    public string TypeAntibiotherapie { get; set; } = null!;

    public int Duree { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
