using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ComplicationCrisesDouleureuse
{
    public int IdCrisesDouleureuse { get; set; }

    public int PatientId { get; set; }

    public bool CrisesDouleureuse { get; set; }

    public int Nombre { get; set; }

    public DateOnly Date { get; set; }

    public string Siege { get; set; } = null!;

    public bool? ConclusionAuxUrgence { get; set; }

    public bool? Hospitalisation { get; set; }

    public bool? HyperhydratationPerso { get; set; }

    public bool? HyperhydratationIv { get; set; }

    public bool? AntalgiquesPalliersI { get; set; }

    public bool? AntalgiquesPalliersIi { get; set; }

    public bool? AntalgiquesPalliersIii { get; set; }

    public bool? TransfusionSimple { get; set; }

    public bool? EchangeTransfusionnel { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
