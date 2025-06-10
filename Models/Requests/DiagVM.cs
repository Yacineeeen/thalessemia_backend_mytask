using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;


namespace ThalasemiaBackEnd.Models.Requests;
public partial class DiagVM
{

    [Required(ErrorMessage = "PatientId is required")]
    public int PatientId { get; set; }

    public bool? Anemie { get; set; }

    public bool? Splenomegalie { get; set; }

    [Required(ErrorMessage = "ComplicationAigue is required")]
    [StringLength(50, ErrorMessage = "ComplicationAigue can't be longer than 50 characters")]
    public bool ComplicationAigue { get; set; }

    public string? SpecificationCa { get; set; }

    [Required(ErrorMessage = "EnqueteFamiliale is required")]
    [StringLength(50, ErrorMessage = "EnqueteFamiliale can't be longer than 50 characters")]
    public bool EnqueteFamiliale { get; set; }

    public string? SpecificationEf { get; set; }

    [Required(ErrorMessage = "AutreComplication is required")]
    [StringLength(50, ErrorMessage = "AutreComplication can't be longer than 50 characters")]

    public bool AutreComplication { get; set; }

    public string? SpecificationAutre { get; set; }

    [Required(ErrorMessage = "Age is required")]
    [StringLength(2, ErrorMessage = "Age can't be longer than 2 digits")]
    [Range(0, 255, ErrorMessage = "Age must be between 0 and 255")]

    public byte Age { get; set; }

    public short? Poids { get; set; }

    public short? Taille { get; set; }

    public bool? Ictere { get; set; }

    public bool? SplenomegalieCourant { get; set; }

    [Required(ErrorMessage = "Hemoglobine is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Hemoglobine must be greater than or equal to 0")]
    public double Hemoglobine { get; set; }

    [Required(ErrorMessage = "Reticulocyte is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Reticulocyte must be greater than or equal to 0")]
    public double Reticulocyte { get; set; }

    [Required(ErrorMessage = "NbrGlobulesBlancs is required")]
    [Range(0, double.MaxValue, ErrorMessage = "NbrGlobulesBlancs must be greater than or equal to 0")]
    public double NbrGlobulesBlancs { get; set; }

    [Required(ErrorMessage = "TauxPlaquette is required")]
    [Range(0, double.MaxValue, ErrorMessage = "TauxPlaquette must be greater than or equal to 0")]
    public double TauxPlaquette { get; set; }

    [Required(ErrorMessage = "Ferritine is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Ferritine must be greater than or equal to 0")]
    public double Ferritine { get; set; }

    [Required(ErrorMessage = "ElectrophoreseAvantPremiereTransfusion is required")]
    public bool ElectrophoreseAvantPremiereTransfusion { get; set; }

    public byte? HbHbA { get; set; }

    public byte? HbA2 { get; set; }

    public byte? HbF { get; set; }

    public byte? HbS { get; set; }

    [StringLength(50, ErrorMessage = "Autre can't be longer than 50 characters")]

    public string? AutreHb { get; set; }


}
