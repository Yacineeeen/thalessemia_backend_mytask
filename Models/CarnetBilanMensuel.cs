using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class CarnetBilanMensuel
{
    public int IdBilan { get; set; }

    public int IdVisite { get; set; }

    public DateOnly? Date { get; set; }

    public int? VolumeTransfused { get; set; }

    public int? Hb { get; set; }

    public int? Plaquette { get; set; }

    public int? Pnn { get; set; }

    public int? Reticulocytes { get; set; }

    public int? PostTransfusionalHb { get; set; }

    public int? Chh { get; set; }

    public int? Rai { get; set; }

    public string? ReactionTransfusionnelle { get; set; }

    public int? Ldh { get; set; }

    public int? CreatinineSerique { get; set; }

    public int? Glycémie { get; set; }

    public string? AutreExamen { get; set; }

    public virtual Visite IdVisiteNavigation { get; set; } = null!;
}
