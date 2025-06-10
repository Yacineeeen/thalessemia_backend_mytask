using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;
namespace ThalasemiaBackEnd.Models.Requests;

public partial class CarteTransfusionnellePatientVM
{
    [Required(ErrorMessage = "PatientId is required")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "Abo is required")]
    [StringLength(2, ErrorMessage = "Abo can't be longer than 2 characters")]
    [RegularExpression("^(A|B|O|AB)$", ErrorMessage = "Abo must be 'A', 'B', 'O'or 'AB'")]
    public string Abo { get; set; } = null!;

    [Required(ErrorMessage = "Rhesus is required")]
    [StringLength(10, ErrorMessage = "Rhesus can't be longer than 10 characters")]
    [RegularExpression("^[NP ]$", ErrorMessage = "Rhesus must be 'N' or 'P'")]
    public string Rhesus { get; set; } = null!;

    [Required(ErrorMessage = "PhenotypeC is required")]
    [StringLength(2, ErrorMessage = "PhenotypeC can't be longer than 2 characters")]
    [RegularExpression("^(c|C)$", ErrorMessage = "PhenotypeC must be 'C' or 'c'")]
    public string PhenotypeC { get; set; } = null!;

    [Required(ErrorMessage = "PhenotypeE is required")]
    [StringLength(2, ErrorMessage = "PhenotypeE can't be longer than 2 characters")]
    [RegularExpression("^(f|F)$", ErrorMessage = "PhenotypeE must be 'F' or 'f'")]
    public string PhenotypeE { get; set; } = null!;

    [Required(ErrorMessage = "Kell is required")]
    [StringLength(10, ErrorMessage = "Kell can't be longer than 10 characters")]
    [RegularExpression("^[NP ]$", ErrorMessage = "Kell must be 'N' or 'P'")]
    public string Kell { get; set; } = null!;



}
