using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Chelateur
{
    public short ChelateurId { get; set; }

    public string NomChelateur { get; set; } = null!;

    public virtual ICollection<ApchelationActuelle> ApchelationActuelles { get; set; } = new List<ApchelationActuelle>();

    public virtual ICollection<ChelationDouzeMoi> ChelationDouzeMois { get; set; } = new List<ChelationDouzeMoi>();

    public virtual ICollection<SdchelationActuelle> SdchelationActuelles { get; set; } = new List<SdchelationActuelle>();

    public virtual ICollection<StchelationActuelle> StchelationActuelles { get; set; } = new List<StchelationActuelle>();

    public virtual ICollection<TraitementChelateurReçu> TraitementChelateurReçus { get; set; } = new List<TraitementChelateurReçu>();

    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();
}
