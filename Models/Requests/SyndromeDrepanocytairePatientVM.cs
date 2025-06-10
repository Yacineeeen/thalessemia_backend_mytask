using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;
namespace ThalasemiaBackEnd.Models.Requests;

public partial class SyndromeDrepanocytairePatientVM
{
    public int PatienId { get; set; }

    [Required(ErrorMessage = "SdTypeMaladie is required")]
    [StringLength(50, ErrorMessage = "SdTypeMaladie can't be longer than 50 characters")]

    public string SdTypeMaladie { get; set; } = null!;

    [Required(ErrorMessage = "SBeta is required")]
    [StringLength(50, ErrorMessage = "SBeta can't be longer than 50 characters")]

    public string? SBeta { get; set; }

    [StringLength(50, ErrorMessage = "Preciser can't be longer than 50 characters")]

    public string? Preciser { get; set; }



 
}
