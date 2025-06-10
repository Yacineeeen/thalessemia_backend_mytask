using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models;

public partial class FacteursRisqueAvcVM
{
    public int PatientId { get; set; }

    public bool Avcfs { get; set; }

    public bool Atcd { get; set; }

    [Required(ErrorMessage = "DateAtcd is required")]
    public DateOnly? DateAtcd { get; set; }

    public bool Atcdsta { get; set; }

    [Required(ErrorMessage = "DateSta is required")]
    public DateOnly? DateSta { get; set; }

    public bool Atcdait { get; set; }

    [Required(ErrorMessage = "DateAit is required")]
    public DateOnly? DateAit { get; set; }

    public bool Atcdpriapisme { get; set; }

    [Required(ErrorMessage = "DatePriapisme is required")]
    public DateOnly? DatePriapisme { get; set; }

    public bool DisparitionRapideavant1ans { get; set; }

    public bool EpisodeAnemie { get; set; }

    public DateOnly? DateEposodeAn { get; set; }

    public bool DimonutionRendement { get; set; }

    
    [Required(ErrorMessage = "Depuis is required")]
    [Range(0, 255, ErrorMessage = "Depuis must be between 0 and 255")]

    public int? Depuis { get; set; }

    public bool HbBase { get; set; }

    public bool Gb { get; set; }

    public bool Pnn { get; set; }

    public bool Hbf { get; set; }

}
