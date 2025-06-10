using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class PerscriptionMedicale
{
    public int PerscriptionId { get; set; }

    public int IdVisite { get; set; }

    public string BilanVisite { get; set; } = null!;

    public string? AutreBilan { get; set; }

    public string TypeProduitSanguin { get; set; } = null!;

    public string? AutretypeProduitSanguin { get; set; }

    public bool? QualitéSangFiltre { get; set; }

    public bool? QualitéSangLave { get; set; }

    public bool? QualitéSangIrradie { get; set; }

    public int Quantité { get; set; }

    public int Durree { get; set; }

    public string? AutrePrescription { get; set; }

    public virtual Visite IdVisiteNavigation { get; set; } = null!;
}
