using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class InfectionMeningite
{
    public int IdInfectionMeningite { get; set; }

    public int PatientId { get; set; }

    public bool Meningite { get; set; }

    public int Nombre { get; set; }

    public DateOnly Date { get; set; }

    public string LieuHospitalisation { get; set; } = null!;

    public bool? SiegesMeninges { get; set; }

    public bool? Cephalees { get; set; }

    public bool? Fievre { get; set; }

    public bool? SignesNeurologique { get; set; }

    public bool? Autre { get; set; }

    public string? PreciserAutre { get; set; }

    public string PonctionLombaire { get; set; } = null!;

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

    public bool? Sequelles { get; set; }

    public string? PreciserSequelles { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
