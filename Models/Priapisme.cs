using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Priapisme
{
    public int IdPriapisme { get; set; }

    public int PatientId { get; set; }

    public bool Priapisme1 { get; set; }

    public int Nombre { get; set; }

    public DateOnly Date { get; set; }

    public DateOnly HeureSurvenue { get; set; }

    public int DureeEpisode { get; set; }

    public bool? ErectionDoulouruse { get; set; }

    public bool? ErectionNonDouloureuse { get; set; }

    public bool? Autre { get; set; }

    public string? PreciserAutre { get; set; }

    public bool Hospitalisation { get; set; }

    public string? LieuHospitalisation { get; set; }

    public bool? HyperhydratationPerso { get; set; }

    public bool? HyperhydratationIv { get; set; }

    public bool? AntalgiquesPalliesI { get; set; }

    public bool? AntalgiquePallierIi { get; set; }

    public bool? AntalgiquePallierIii { get; set; }

    public bool? TransfusionSimple { get; set; }

    public bool? EchangeTransfusionnel { get; set; }

    public bool ResolutionSpontanee { get; set; }

    public int? DureePriapisme { get; set; }

    public bool TraitementMedicalSpecifique { get; set; }

    public int? DelaiTraitementMedical { get; set; }

    public string? TypeTraitementMedical { get; set; }

    public bool TraitementChirurgical { get; set; }

    public int? DelaiTraitementChirurgical { get; set; }

    public string? TypeTraitementChirurgical { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
