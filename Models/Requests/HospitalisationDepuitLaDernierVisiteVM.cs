using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models;

public partial class HospitalisationDepuitLaDernierVisiteVM
{
    [Required(ErrorMessage = "HospitalisationId is required")]
    public int HospitalisationId { get; set; }

    [Required(ErrorMessage = "IdVisite is required")]
    public int IdVisite { get; set; }

    [Required(ErrorMessage = "Hospitalisation is required")]
    public bool Hospitalisation { get; set; }


    public DateOnly? Date { get; set; }

    public int? DureeHospitalisation { get; set; }

    public string? LieuHospitalisation { get; set; }

    public string? Diagnostic { get; set; }

    public string? TraitementReçu { get; set; }

    public string? Evolution { get; set; }

 
}
