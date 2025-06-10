using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models;

public partial class TransplantationMoelleOsseuseVM
{
    public int PatientId { get; set; }

    public bool? TypageHla { get; set; }

    public DateTime? TypageHladate { get; set; }

    public bool? DonneurIntraFamilialeHla { get; set; }

    public bool? MembreFamilleNonTeste { get; set; }

    [StringLength(500, ErrorMessage = "Specifier can't be longer than 500 characters")]

    public string? MembreFamilleNonTesteSpecification { get; set; }

    public bool? Gmo { get; set; }

    public DateTime? Gmodate { get; set; }

    public bool? GuerisonApresGmo { get; set; }

 
}
