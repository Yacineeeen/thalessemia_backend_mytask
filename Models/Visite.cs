using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Visite
{
    public int VisiteId { get; set; }

    public int PatientId { get; set; }

    public int UserId { get; set; }

    public DateTime DateVisite { get; set; }

    public int? NbVisite { get; set; }

    public virtual ICollection<BilanAnnuel> BilanAnnuels { get; set; } = new List<BilanAnnuel>();

    public virtual ICollection<BilanSemesriel> BilanSemesriels { get; set; } = new List<BilanSemesriel>();

    public virtual ICollection<BilanTrimestriel> BilanTrimestriels { get; set; } = new List<BilanTrimestriel>();

    public virtual ICollection<BilansPeriodiquePrevu> BilansPeriodiquePrevus { get; set; } = new List<BilansPeriodiquePrevu>();

    public virtual ICollection<CarnetBilanMensuel> CarnetBilanMensuels { get; set; } = new List<CarnetBilanMensuel>();

    public virtual ICollection<ExamenPhysique> ExamenPhysiques { get; set; } = new List<ExamenPhysique>();

    public virtual ICollection<HospitalisationDepuitLaDernierVisite> HospitalisationDepuitLaDernierVisites { get; set; } = new List<HospitalisationDepuitLaDernierVisite>();

    public virtual ICollection<OrdonnancedeSortie> OrdonnancedeSorties { get; set; } = new List<OrdonnancedeSortie>();

    public virtual Patient Patient { get; set; } = null!;

    public virtual ICollection<PerscriptionMedicale> PerscriptionMedicales { get; set; } = new List<PerscriptionMedicale>();

    public virtual ICollection<PlaintesFonctionnelle> PlaintesFonctionnelles { get; set; } = new List<PlaintesFonctionnelle>();

    public virtual ICollection<TraitementChelateurReçu> TraitementChelateurReçus { get; set; } = new List<TraitementChelateurReçu>();

    public virtual User User { get; set; } = null!;
}
