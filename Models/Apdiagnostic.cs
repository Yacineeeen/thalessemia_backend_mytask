using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Apdiagnostic
{
    public int PatientId { get; set; }

    public bool? Anemie { get; set; }

    public bool? Splenomegalie { get; set; }

    public bool? AutresCirconstances { get; set; }

    public string? Specification { get; set; }

    public short? Age { get; set; }

    public short? Poids { get; set; }

    public short? Taille { get; set; }

    public bool? Jaundice { get; set; }

    public bool? SplenomegalieCourant { get; set; }

    public bool? Hepatomegalie { get; set; }

    public bool? AnomaliesSquelettiques { get; set; }

    public bool? DysmorphieFaciale { get; set; }

    public double? Hemoglobine { get; set; }

    public double? NbrGlobulesBlancs { get; set; }

    public double? TauxPlaquette { get; set; }

    public double? Ferritine { get; set; }

    public bool ElectrophoreseAvantPremiereTransfusion { get; set; }

    public byte? HbHbA { get; set; }

    public byte? HbA2 { get; set; }

    public byte? HbF { get; set; }

    public string? AutreTestDiagnostique { get; set; }

    public virtual AutreAnemiesPolytransfusee Patient { get; set; } = null!;
}
