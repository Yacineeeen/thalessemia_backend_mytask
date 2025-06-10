using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models.Requests;

public partial class ChelationDouzeMoiVM
{
    [Required(ErrorMessage = "PatientId is required")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "ChelateurId is required")]
    public short ChelateurId { get; set; }

    [Required(ErrorMessage = "Posologie is required")]
    [StringLength(2, ErrorMessage = "Posologie can't be longer than 2 digits")]
    [Range(0, 255, ErrorMessage = "Posologie must be between 0 and 255")]
    public double Posologie { get; set; }

    [Required(ErrorMessage = "Depuis is required")]
    [StringLength(2, ErrorMessage = "Depuis can't be longer than 2 digits")]
    [Range(0, 255, ErrorMessage = "Depuis must be between 0 and 255")]
    public short Depuis { get; set; }

    [Required(ErrorMessage = "Voie is required")]
    [StringLength(100, ErrorMessage = "Voie can't be longer than 100 characters")]
    public string Voie { get; set; } = null!;

    [Required(ErrorMessage = "Observance is required")]
    [StringLength(100, ErrorMessage = "Observance can't be longer than 100 characters")]
    public string Observance { get; set; } = null!;

}
