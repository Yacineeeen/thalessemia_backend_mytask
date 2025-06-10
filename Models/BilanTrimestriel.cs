using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class BilanTrimestriel
{
    public int IdBilansT { get; set; }

    public int IdVisite { get; set; }

    public int Poid { get; set; }

    public string? ObservationPoid { get; set; }

    public int Ferrtine { get; set; }

    public string? ObservationFerritine { get; set; }

    public int Asat { get; set; }

    public int Alat { get; set; }

    public int CreatinineSerique { get; set; }

    public string? ObservationCreatinie { get; set; }

    public int Microalbuminurie { get; set; }

    public string? ObservationMicroalb { get; set; }

    public int Proteinurie { get; set; }

    public int Glycerie { get; set; }

    public virtual Visite IdVisiteNavigation { get; set; } = null!;
}
