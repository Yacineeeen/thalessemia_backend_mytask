using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models;

public partial class SplenectomieVM
{
    public int PatientId { get; set; }

    public bool? Splenectomie1 { get; set; }

    [Required(ErrorMessage = "Ages is required")]

    [Range(0, 255, ErrorMessage = "Age must be between 0 and 255")]

    public byte Age { get; set; }

    [StringLength(50, ErrorMessage = "Specifier can't be longer than 50 characters")]

    public string? Specifier { get; set; }

   
}
