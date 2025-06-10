using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class TraitementChelateurReçu
{
    public int VisiteId { get; set; }

    public short ChelateurId { get; set; }

    public double Posologie { get; set; }

    public short Depuis { get; set; }

    public string Voie { get; set; } = null!;

    public string Observance { get; set; } = null!;

    public virtual Chelateur Chelateur { get; set; } = null!;

    public virtual Visite Visite { get; set; } = null!;
}
