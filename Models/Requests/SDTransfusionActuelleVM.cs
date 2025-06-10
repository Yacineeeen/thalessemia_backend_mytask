using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models;

public partial class SdtransfusionActuelleVM
{
    public int PatientId { get; set; }

    [StringLength(50, ErrorMessage = "Type can't be longer than 50 characters")]

    public string? Type { get; set; }

    public DateOnly? DateDerniere { get; set; }

    [Range(0, 255, ErrorMessage = "Volume must be between 0 and 255")]

    public int? Volume { get; set; }

    [Range(0, 255, ErrorMessage = "Hb must be between 0 and 255")]

    public double? Hb { get; set; }

    [Range(0, 255, ErrorMessage = "HbsAvant must be between 0 and 255")]

    public double? HbsAvant { get; set; }

    [Range(0, 255, ErrorMessage = "HbsApres must be between 0 and 255")]

    public double? HbsApres { get; set; }

}
