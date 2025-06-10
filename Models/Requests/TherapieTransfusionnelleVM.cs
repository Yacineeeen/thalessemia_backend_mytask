using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models.Requests;

public partial class TherapieTransfusionnelleVM
{

    public int PatientId { get; set; }

    public bool? Transfusion { get; set; }

    [Range(0, 255, ErrorMessage = "Age must be between 0 and 255")]

    public int? Age { get; set; }

    [Range(0, 255, ErrorMessage = "TotalNumbreTransfusion must be between 0 and 255")]

    public int? TotalNumbreTransfusion { get; set; }

    public bool? TransfusionOccasionnelle { get; set; }

    [StringLength(50, ErrorMessage = "IndicationTransfusionOcca can't be longer than 50 characters")]
    public string? IndicationTransfusionOcca { get; set; }

    public bool? EchangeTransfusionOccasionnelle { get; set; }

    [StringLength(50, ErrorMessage = "IndicationEchangeTransfusionOcca can't be longer than 50 characters")]
    public string? IndicationEchangeTransfusionOcca { get; set; }

    [StringLength(50, ErrorMessage = "PreciserAutre can't be longer than 50 characters")]
    public string? PreciserAutre { get; set; }

    public bool? TransfusionReguliereSimple { get; set; }

    [StringLength(50, ErrorMessage = "IndicationTransfusionReg can't be longer than 50 characters")]
    public string? IndicationTransfusionReg { get; set; }

    public DateOnly? DateDebTranssimple { get; set; }

    public bool? TransfusionReguliereArretes { get; set; }

    public DateOnly? DateArretesTransSimple { get; set; }

    public bool? EchangeTransfusionReguliers { get; set; }

    [StringLength(50, ErrorMessage = "IndicationEchangeTransfusionReg can't be longer than 50 characters")]
    public string? IndicationEchangeTransfusionReg { get; set; }

    public DateOnly? DateDebEchangeTranssimple { get; set; }

    public bool? EtpregulieresArretes { get; set; }

    public DateOnly? DateArretesEtp { get; set; }

    public bool? Sang12moisAvantInclusion { get; set; }

    [StringLength(50, ErrorMessage = "TypeTransfusion can't be longer than 50 characters")]
    public string? TypeTransfusion { get; set; }

    [Range(0, 255, ErrorMessage = "NbreTransfusion must be between 0 and 255")]

    public int? NbreTransfusion { get; set; }

    [Range(0, 255, ErrorMessage = "AverageVolumeTranfusion must be between 0 and 255")]

    public int? AverageVolumeTranfusion { get; set; }

    public bool? CrRedScells { get; set; }

    [StringLength(50, ErrorMessage = "DernierRai can't be longer than 50 characters")]
    public string? DernierRai { get; set; }

    public bool? TransfusionReaction { get; set; }

    [StringLength(50, ErrorMessage = "Nom can't be longer than 50 characters")]
    public string? SpecifiertransfusionReaction { get; set; }

    [Required(ErrorMessage = "VoieTransfusion is required")]
    public string? VoieTransfusion { get; set; }

  
}
