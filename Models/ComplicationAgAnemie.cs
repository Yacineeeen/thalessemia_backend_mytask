using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ComplicationAgAnemie
{
    public int IdAgAnemie { get; set; }

    public int PatientId { get; set; }

    public bool? AggravationAnemie { get; set; }

    public int? Nombre { get; set; }

    public DateOnly? Date { get; set; }

    public bool? AggravationPaleur { get; set; }

    public bool? AggravationIctere { get; set; }

    public bool? UrinesPlusFoncee { get; set; }

    public bool? Fievre { get; set; }

    public bool? AugmentationVolumeRate { get; set; }

    public int? PreciserAvr { get; set; }

    public bool? SigneChoc { get; set; }

    public bool? Autre { get; set; }

    public string? PreciserAutre { get; set; }

    public int? Hemogramme { get; set; }

    public int? Hb { get; set; }

    public int? Recticulocytes { get; set; }

    public int? Pnn { get; set; }

    public int? Plaquettes { get; set; }

    public string? LieuHospitalisation { get; set; }

    public bool? HyperhydratationPerso { get; set; }

    public bool? HyperhydratationIv { get; set; }

    public bool? AntalgiquesPalliesI { get; set; }

    public bool? AntalgiquePallierIi { get; set; }

    public bool? AntalgiquePallierIii { get; set; }

    public bool? TransfusionSimple { get; set; }

    public bool? AutreTraitement { get; set; }

    public string? PreciserAutreTraitement { get; set; }

    public string? DiagnosticPresume { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
