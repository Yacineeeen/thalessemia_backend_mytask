using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Patient
{
    public int PatientId { get; set; }

    public string NumeroDossier { get; set; } = null!;

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public DateTime DateNaissance { get; set; }

    public string Sexe { get; set; } = null!;

    public string? Residence { get; set; }

    public string Addresse { get; set; } = null!;

    public string NumTelephone { get; set; } = null!;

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

    public byte NbrSiblings { get; set; }

    public byte NbrSiblingsAvecMaladie { get; set; }

    public bool? NotionConseilGenetiquePourParents { get; set; }

    public int MaladieId { get; set; }

    public DateTime DateInclusion { get; set; }

    public int InclusionPar { get; set; }

    public bool RecycleBin { get; set; }

    public bool Archive { get; set; }

    public string? RaisonArchive { get; set; }

    public bool Hospitalisation { get; set; }

    public byte NbrHospitalisation { get; set; }

    public virtual AngioIrmcerbrale? AngioIrmcerbrale { get; set; }

    public virtual AutreAnemiesPolytransfusee? AutreAnemiesPolytransfusee { get; set; }

    public virtual AutreInfection? AutreInfection { get; set; }

    public virtual AutresComplication? AutresComplication { get; set; }

    public virtual AutresComplicationsSd? AutresComplicationsSd { get; set; }

    public virtual BilanThromobophilie? BilanThromobophilie { get; set; }

    public virtual CarteTransfusionnellePatient? CarteTransfusionnellePatient { get; set; }

    public virtual ICollection<CarteTransfusionnel> CarteTransfusionnels { get; set; } = new List<CarteTransfusionnel>();

    public virtual Chelation? Chelation { get; set; }

    public virtual ICollection<ChelationDouzeMoi> ChelationDouzeMois { get; set; } = new List<ChelationDouzeMoi>();

    public virtual Cholecystectomie? Cholecystectomie { get; set; }

    public virtual Complication? Complication { get; set; }

    public virtual ICollection<ComplicationAgAnemie> ComplicationAgAnemies { get; set; } = new List<ComplicationAgAnemie>();

    public virtual ICollection<ComplicationAvc> ComplicationAvcs { get; set; } = new List<ComplicationAvc>();

    public virtual ComplicationCoeur? ComplicationCoeur { get; set; }

    public virtual ICollection<ComplicationCrisesDouleureuse> ComplicationCrisesDouleureuses { get; set; } = new List<ComplicationCrisesDouleureuse>();

    public virtual ComplicationDeveloppementPubertaire? ComplicationDeveloppementPubertaire { get; set; }

    public virtual ComplicationFoie? ComplicationFoie { get; set; }

    public virtual ComplicationGlucidique? ComplicationGlucidique { get; set; }

    public virtual ComplicationHypothyroidie? ComplicationHypothyroidie { get; set; }

    public virtual ComplicationInsuffisanceSurrenalienne? ComplicationInsuffisanceSurrenalienne { get; set; }

    public virtual ComplicationOsteoporose? ComplicationOsteoporose { get; set; }

    public virtual ICollection<ComplicationThoraciqueAigu> ComplicationThoraciqueAigus { get; set; } = new List<ComplicationThoraciqueAigu>();

    public virtual EchodopplerTransc? EchodopplerTransc { get; set; }

    public virtual EtatBaseMaladie? EtatBaseMaladie { get; set; }

    public virtual EvaluationRendement? EvaluationRendement { get; set; }

    public virtual FacteursRisqueAvc? FacteursRisqueAvc { get; set; }

    public virtual HospitalisationDouzeMoi? HospitalisationDouzeMoi { get; set; }

    public virtual HydroxyreaSd? HydroxyreaSd { get; set; }

    public virtual Hydroxyuree? Hydroxyuree { get; set; }

    public virtual ICollection<InfectionMeningite> InfectionMeningites { get; set; } = new List<InfectionMeningite>();

    public virtual ICollection<InfectionOsteomyeliteAigue> InfectionOsteomyeliteAigues { get; set; } = new List<InfectionOsteomyeliteAigue>();

    public virtual ICollection<InfectionPulmonaire> InfectionPulmonaires { get; set; } = new List<InfectionPulmonaire>();

    public virtual CategorieMaladie Maladie { get; set; } = null!;

    public virtual NiveauEducation? NiveauEducation { get; set; }

    public virtual ICollection<Priapisme> Priapismes { get; set; } = new List<Priapisme>();

    public virtual Splenectomie? Splenectomie { get; set; }

    public virtual SyndromeDrepanocytairePatient? SyndromeDrepanocytairePatient { get; set; }

    public virtual SyndromeThalassemiquePatient? SyndromeThalassemiquePatient { get; set; }

    public virtual ICollection<ThromboseArtereCentralRetine> ThromboseArtereCentralRetines { get; set; } = new List<ThromboseArtereCentralRetine>();

    public virtual ICollection<ThromboseRenale> ThromboseRenales { get; set; } = new List<ThromboseRenale>();

    public virtual TransplantationMoelleOsseuse? TransplantationMoelleOsseuse { get; set; }

    public virtual ICollection<Visite> Visites { get; set; } = new List<Visite>();

    public virtual ICollection<Chelateur> Chelateurs { get; set; } = new List<Chelateur>();
}
