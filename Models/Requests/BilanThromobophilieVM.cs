using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models;

public partial class BilanThromobophilieVM
{
    public int PatientId { get; set; }

    [Required(ErrorMessage = "ProteineS is required")]
    [Range(0, 255, ErrorMessage = "ProteineS must be between 0 and 255")]
    public int ProteineS { get; set; }

    [Required(ErrorMessage = "ProteineC is required")]
    [Range(0, 255, ErrorMessage = "ProteineC must be between 0 and 255")]
    public int ProteineC { get; set; }

    [Required(ErrorMessage = "AntiThrombineIii is required")]
    [Range(0, 255, ErrorMessage = "AntiThrombineIii must be between 0 and 255")]
    public int AntiThrombineIii { get; set; }

    [Required(ErrorMessage = "AcAntiphospholipides is required")]
    [Range(0, 255, ErrorMessage = "AcAntiphospholipides must be between 0 and 255")]
    public int AcAntiphospholipides { get; set; }

    public bool ResistanceProtC { get; set; }

    [StringLength(50, ErrorMessage = "Autre can't be longer than 50 characters")]

    public string? Autre { get; set; }

}
