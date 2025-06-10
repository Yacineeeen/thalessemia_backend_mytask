using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Sdtransfusion
{
    public int PatientId { get; set; }

    public short? AgePremiereTransfusion { get; set; }

    public bool TransfusionOccasionnelle { get; set; }

    public string? IndicationTransfusionOccasionnele { get; set; }

    public bool EchangeTransfusionOccasionnele { get; set; }

    public string? IndicationEchangeTransfusionOccasionnele { get; set; }

    public bool TransfusionReguliereSimple { get; set; }

    public string? IndicationTransfusionReguliereSimple { get; set; }

    public DateOnly? DateDebutTransfusionSimple { get; set; }

    public bool? TransfusionReguliereArretes { get; set; }

    public DateOnly? DateArretesTransfusionSimple { get; set; }

    public bool EchangeTransfusionReguliere { get; set; }

    public string? Indication { get; set; }

    public DateOnly? DateDebut { get; set; }

    public bool? EtpreguliereArretes { get; set; }

    public DateOnly? DateArretesEtp { get; set; }

    public bool Transfusion12mois { get; set; }

    public int? NbrTransfusion12mois { get; set; }

    public double? AvgVolumeTransfusion12mois { get; set; }

    public bool? Cg { get; set; }

    public string? DernierRai { get; set; }

    public string? SpecificationDernierRai { get; set; }

    public bool? ReactionTransfusion { get; set; }

    public string? SpecificationReactionTransfusion { get; set; }

    public string? VoieTransfusion { get; set; }

    public virtual SyndromeDrepanocytairePatient Patient { get; set; } = null!;
}
