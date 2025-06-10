using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models;

public partial class EtatBaseMaladieVM
{
    public int PatientId { get; set; }

    [Range(0, 255, ErrorMessage = "Volume must be between 0 and 255")]

    public int? Volume { get; set; }

    [Range(0, 255, ErrorMessage = "HbF must be between 0 and 255")]

    public int? HbF { get; set; }

    public DateOnly? DatehbF { get; set; }

    [Range(0, 255, ErrorMessage = "HbS must be between 0 and 255")]

    public int? HbS { get; set; }

    public DateOnly? DatehbS { get; set; }

    [Range(0, 255, ErrorMessage = "HbA must be between 0 and 255")]

    public int? HbA { get; set; }

    public DateOnly? DatehbA { get; set; }

    [Range(0, 255, ErrorMessage = "HbBase must be between 0 and 255")]

    public int? HbBase { get; set; }

    [Range(0, 255, ErrorMessage = "Retic must be between 0 and 255")]

    public int? Retic { get; set; }

    [Range(0, 255, ErrorMessage = "Gbbase must be between 0 and 255")]

    public int? Gbbase { get; set; }

    [Range(0, 255, ErrorMessage = "Pnn must be between 0 and 255")]

    public int? Pnn { get; set; }

    [Range(0, 255, ErrorMessage = "PlaquetteBase must be between 0 and 255")]

    public int? PlaquetteBase { get; set; }


}
