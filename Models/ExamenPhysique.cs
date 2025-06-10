using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ExamenPhysique
{
    public int ExamenId { get; set; }

    public int IdVisite { get; set; }

    public int Poid { get; set; }

    public int Taille { get; set; }

    public int? Pc { get; set; }

    public int? Rate { get; set; }

    public int? Foie { get; set; }

    public bool Ictere { get; set; }

    public bool UrinesRouges { get; set; }

    public bool DysmorphirFaciale { get; set; }

    public int FrequenceRespiration { get; set; }

    public int FrequenceCardiaque { get; set; }

    public int PaSystolique { get; set; }

    public int PaDiastolique { get; set; }

    public string Auscultation { get; set; } = null!;

    public string? Preciser { get; set; }

    public bool AutreAnomalies { get; set; }

    public string? PreciserAnemalie { get; set; }

    public virtual Visite IdVisiteNavigation { get; set; } = null!;
}
