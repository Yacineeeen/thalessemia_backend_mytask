using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models;

public partial class SdchelationActuelleVM
{
    public int PatientId { get; set; }

    public short ChelateurId { get; set; }

    [Required(ErrorMessage = "Posologie is required")]
    [Range(0, 255, ErrorMessage = "Posologie must be between 0 and 255")]
    public double Posologie { get; set; }

    [Required(ErrorMessage = "Voie is required")]
    [StringLength(50, ErrorMessage = "Voie can't be longer than 50 characters")]
    public string Voie { get; set; } = null!;

}
