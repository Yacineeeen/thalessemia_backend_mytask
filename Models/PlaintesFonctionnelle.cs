using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class PlaintesFonctionnelle
{
    public int PlaintesId { get; set; }

    public int IdVisite { get; set; }

    public bool? PlaintesFonctionnelle1 { get; set; }

    public string? Type { get; set; }

    public string? EvolutionActuelle { get; set; }

    public virtual Visite IdVisiteNavigation { get; set; } = null!;
}
