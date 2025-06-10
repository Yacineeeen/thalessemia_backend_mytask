using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models.Requests;

public partial class ChelationVM
{
    [Required(ErrorMessage = "PatientId is required")]

    public int PatientId { get; set; }

    [Required(ErrorMessage = "Chelation1 is required")]
    [StringLength(50, ErrorMessage = "Chelation1 can't be longer than 50 characters")]

    public bool Chelation1 { get; set; }

    [Required(ErrorMessage = "Age is required")]
    [Range(0, 255, ErrorMessage = "Age must be between 0 and 255")]
    public byte? Age { get; set; }

    public short? DureeTraitement { get; set; }

    [Required(ErrorMessage = "Chelateur12mois is required")]

    public bool Chelateur12mois { get; set; }

    [Required(ErrorMessage = "Ferritinemie12mois is required")]
    [StringLength(2, ErrorMessage = "Ferritinemie12mois can't be longer than 2 digits")]
    [Range(0, 255, ErrorMessage = "Ferritinemie12mois must be between 0 and 255")]
    public double Ferritinemie12mois { get; set; }

    public bool? Desferal { get; set; }

    public bool? Exjade { get; set; }

    public bool? Difexa { get; set; }

    public bool? Ferriprox { get; set; }

}
