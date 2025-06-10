using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ThalasemiaBackEnd.Models.Requests;

public partial class PatientVM
{

    public int PatientId { get; set; }

    [Required(ErrorMessage = "NumeroDossier is required")]
    [StringLength(10, ErrorMessage = "NumeroDossier can't be longer than 10 characters")]
    public string NumeroDossier { get; set; } = null!;

    [Required(ErrorMessage = "Nom is required")]
    [StringLength(50, ErrorMessage = "Nom can't be longer than 50 characters")]
    public string Nom { get; set; } = null!;

    [Required(ErrorMessage = "Prenom is required")]
    [StringLength(50, ErrorMessage = "Prenom can't be longer than 50 characters")]
    public string Prenom { get; set; } = null!;

    [Required(ErrorMessage = "DateNaissance is required")]
    public DateTime DateNaissance { get; set; }

    [Required(ErrorMessage = "Sexe is required")]
    [StringLength(1, ErrorMessage = "sexe can't be longer than 1 character")]
    [RegularExpression("^[MF]$", ErrorMessage = "Sexe must be 'M' or 'F'")]
    public string Sexe { get; set; } = null!;

    [StringLength(7, ErrorMessage = "Residence can't be longer than 7 characters")]
    [RegularExpression("^(Rurale|Urbaine)$", ErrorMessage = "Residence must be 'Rurale' or 'Urbaine'")]
    public string? Residence { get; set; }


    [Required(ErrorMessage = "Addresse is required")]
    [StringLength(50, ErrorMessage = "Addresse can't be longer than 50 characters")]
    public string Addresse { get; set; } = null!;

    [Required(ErrorMessage = "NumTelephone is required")]
    [StringLength(8, ErrorMessage = "NumTelephone can't be longer than 8 characters")]
    [RegularExpression(@"^\d{8}$", ErrorMessage = "NumTelephone must be a numeric value of exactly 8 digits")]
    public string NumTelephone { get; set; } = null!;

    [Required(ErrorMessage = "Cnam is required")]
    [RegularExpression("^(non|oui)$", ErrorMessage = "Cnam must be 'oui' or 'non'")]

    public bool Cnam { get; set; }

    public int? NiveauEducationId { get; set; }

    public bool? ActivieProfessionnelle { get; set; }

    
    public bool? ConsanguiniteParents { get; set; }

    public string? SpecificationConsanguiniteParents { get; set; }

    public bool? HemoglobinopathieFamiliale { get; set; }

    public bool? Frere { get; set; }

    public bool? Pere { get; set; }

    public bool? Mere { get; set; }

    public bool? Soeur { get; set; }

    public bool? Autre { get; set; }

    [Required(ErrorMessage = "NbrSiblings is required")]
    [Range(0, byte.MaxValue, ErrorMessage = "NbrSiblings must be greater than or equal to 0")]

    public byte NbrSiblings { get; set; }

    [Required(ErrorMessage = "NbrSiblingsAvecMaladie is required")]
    [Range(0, byte.MaxValue, ErrorMessage = "NbrSiblingsAvecMaladie must be greater than or equal to 0")]
    public byte NbrSiblingsAvecMaladie { get; set; }

    public bool? NotionConseilGenetiquePourParents { get; set; }

    [Required(ErrorMessage = "MaladieId is required")]
    [Range(0, byte.MaxValue, ErrorMessage = "MaladieId must be greater than or equal to 0")]
    public int MaladieId { get; set; }

    [Required(ErrorMessage = "DateInclusion is required")]
    public DateTime DateInclusion { get; set; }

    [Required(ErrorMessage = "InclusionPar is required")]
    public int InclusionPar { get; set; }

    [Required(ErrorMessage = "RecycleBin is required")]
    public bool RecycleBin { get; set; }

    [Required(ErrorMessage = "Archive is required")]
    public bool Archive { get; set; }

    public string? RaisonArchive { get; set; }

    [Required(ErrorMessage = "Hospitalisation is required")]
    public bool Hospitalisation { get; set; }

    [Required(ErrorMessage = "NbrHospitalisation is required")]
    [Range(0, byte.MaxValue, ErrorMessage = "NbrHospitalisation must be greater than or equal to 0")]
    public byte NbrHospitalisation { get; set; }


   

}
