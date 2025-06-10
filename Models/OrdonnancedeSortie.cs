using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class OrdonnancedeSortie
{
    public int IdOrdonnance { get; set; }

    public int IdVisite { get; set; }

    public string NomMeducament { get; set; } = null!;

    public int? DoseParPrise { get; set; }

    public int? RythmeJoursSemaine { get; set; }

    public int? VoieAdministration { get; set; }

    public int? Duree { get; set; }

    public string? AutreRemarque { get; set; }

    public virtual Visite IdVisiteNavigation { get; set; } = null!;
}
