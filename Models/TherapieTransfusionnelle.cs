using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class TherapieTransfusionnelle
{
    public int PatientId { get; set; }

    public bool? Transfusion { get; set; }

    public int? Age { get; set; }

    public int? TotalNumbreTransfusion { get; set; }

    public bool? TransfusionOccasionnelle { get; set; }

    public string? IndicationTransfusionOcca { get; set; }

    public bool? EchangeTransfusionOccasionnelle { get; set; }

    public string? IndicationEchangeTransfusionOcca { get; set; }

    public string? PreciserAutre { get; set; }

    public bool? TransfusionReguliereSimple { get; set; }

    public string? IndicationTransfusionReg { get; set; }

    public DateOnly? DateDebTranssimple { get; set; }

    public bool? TransfusionReguliereArretes { get; set; }

    public DateOnly? DateArretesTransSimple { get; set; }

    public bool? EchangeTransfusionReguliers { get; set; }

    public string? IndicationEchangeTransfusionReg { get; set; }

    public DateOnly? DateDebEchangeTranssimple { get; set; }

    public bool? EtpregulieresArretes { get; set; }

    public DateOnly? DateArretesEtp { get; set; }

    public bool? Sang12moisAvantInclusion { get; set; }

    public string? TypeTransfusion { get; set; }

    public int? NbreTransfusion { get; set; }

    public int? AverageVolumeTranfusion { get; set; }

    public bool? CrRedScells { get; set; }

    public string? DernierRai { get; set; }

    public bool? TransfusionReaction { get; set; }

    public string? SpecifiertransfusionReaction { get; set; }

    public string? VoieTransfusion { get; set; }

    public virtual SyndromeDrepanocytairePatient Patient { get; set; } = null!;
}
