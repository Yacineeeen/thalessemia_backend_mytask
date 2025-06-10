using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Sddiagnostic
{
    public int PatientId { get; set; }

    public bool? Anemie { get; set; }

    public bool? Splenomegalie { get; set; }

    public bool ComplicationAigue { get; set; }

    public string? SpecificationCa { get; set; }

    public bool EnqueteFamiliale { get; set; }

    public string? SpecificationEf { get; set; }

    public bool AutreComplication { get; set; }

    public string? SpecificationAutre { get; set; }

    public byte Age { get; set; }

    public short? Poids { get; set; }

    public short? Taille { get; set; }

    public bool? Ictere { get; set; }

    public bool? SplenomegalieCourant { get; set; }

    public double Hemoglobine { get; set; }

    public double Reticulocyte { get; set; }

    public double NbrGlobulesBlancs { get; set; }

    public double TauxPlaquette { get; set; }

    public double Ferritine { get; set; }

    public bool ElectrophoreseAvantPremiereTransfusion { get; set; }

    public byte? HbHbA { get; set; }

    public byte? HbA2 { get; set; }

    public byte? HbF { get; set; }

    public byte? HbS { get; set; }

    public string? AutreHb { get; set; }

    public virtual SyndromeDrepanocytairePatient Patient { get; set; } = null!;
}
