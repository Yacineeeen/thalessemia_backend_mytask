using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models;

public partial class HydroxyreaSdVM
{

    public int PatientId { get; set; }

    [Required(ErrorMessage = "Hydroxyurea is required")]

    public bool Hydroxyurea { get; set; }

    public DateOnly? Depuis { get; set; }

    public string? Indication { get; set; }

    public double? DoseHydroxyurea { get; set; }

    [Required(ErrorMessage = "Penicilline is required")]

    public bool Penicilline { get; set; }

    [Required(ErrorMessage = "Pneumo is required")]

    public bool Pneumo { get; set; }

    public DateOnly? DatePneumi { get; set; }

    [Required(ErrorMessage = "Meningocoque is required")]

    public bool Meningocoque { get; set; }

    public DateOnly? Datemeningocoque { get; set; }

    public bool HaemophilusB { get; set; }

    public DateOnly? DatehaemophilusB { get; set; }

    [Required(ErrorMessage = "HepatitB is required")]

    public bool HepatitB { get; set; }

    public DateOnly? DatehepatitB { get; set; }

    public string? AutresMedicament { get; set; }


}
