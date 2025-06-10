using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class BilansPeriodiquePrevu
{
    public int IdBilansPrevus { get; set; }

    public int IdVisite { get; set; }

    public string BilanPrevus { get; set; } = null!;

    public string? AutrebilanPrevus { get; set; }

    public DateOnly? ProchainRendezVous { get; set; }

    public virtual Visite IdVisiteNavigation { get; set; } = null!;
}
