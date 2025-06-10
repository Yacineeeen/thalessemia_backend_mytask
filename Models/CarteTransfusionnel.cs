using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class CarteTransfusionnel
{
    public int CarteId { get; set; }

    public int PatientId { get; set; }

    public DateOnly? Date { get; set; }

    public int? NbVisite { get; set; }

    public int? VolumeTransfused { get; set; }

    public int? Hb { get; set; }

    public int? Plaquette { get; set; }

    public int? Pnn { get; set; }

    public int? Reticulocytes { get; set; }

    public int? PostTransfusionalHb { get; set; }

    public int? Chh { get; set; }

    public int? Rai { get; set; }

    public string? ReactionTransfusionnelle { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
