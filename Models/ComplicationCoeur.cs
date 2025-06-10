using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ComplicationCoeur
{
    public int PatientId { get; set; }

    public bool ArretCardiaque { get; set; }

    public bool Echocardiographie { get; set; }

    public DateTime? DateEchocardiographie { get; set; }

    public bool? SignesCardiomypathy { get; set; }

    public int? FractionEjectionSystoliqueGauche { get; set; }

    public bool? SignesHtap { get; set; }

    public bool? AutresAnomaliesEchographiques { get; set; }

    public string? Préciser { get; set; }

    public bool Electrocardiogram { get; set; }

    public bool? ElectrocardiogramAbnormal { get; set; }

    public bool? ExplorationsCardiaquesAutre { get; set; }

    public string? PréciserAutre { get; set; }

    public bool Irmcardiaque { get; set; }

    public virtual ICollection<Irmcoeur> Irmcoeurs { get; set; } = new List<Irmcoeur>();

    public virtual Patient Patient { get; set; } = null!;
}
