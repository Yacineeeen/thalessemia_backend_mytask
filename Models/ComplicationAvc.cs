using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ComplicationAvc
{
    public int IdAvc { get; set; }

    public int PatientId { get; set; }

    public bool Avc { get; set; }

    public int Nombre { get; set; }

    public DateOnly Date { get; set; }

    public bool? Convulsions { get; set; }

    public bool? TroublesDeLaConscience { get; set; }

    public bool? DeficitMoteur { get; set; }

    public bool? Fievre { get; set; }

    public bool? Autre { get; set; }

    public string? PreciserAutre { get; set; }

    public bool? TdmCerebrale { get; set; }

    public string? ResultatTdm { get; set; }

    public bool? AngioIrm { get; set; }

    public string? ResultatIrm { get; set; }

    public string? LieuHospitalisation { get; set; }

    public bool? HyperhydratationPerso { get; set; }

    public bool? HyperhydratationIv { get; set; }

    public bool? AntalgiquesPalliesI { get; set; }

    public bool? AntalgiquePallierIi { get; set; }

    public bool? AntalgiquePallierIii { get; set; }

    public bool? TransfusionSimple { get; set; }

    public bool? EchangeTransfusionnel { get; set; }

    public bool? AutreTraitement { get; set; }

    public string? PreciserAutreTraitement { get; set; }

    public bool? Sequelles { get; set; }

    public string? PreciserSequelles { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
