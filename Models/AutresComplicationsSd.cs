using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class AutresComplicationsSd
{
    public int PatientId { get; set; }

    public bool Dhtr { get; set; }

    public bool Cholecystite { get; set; }

    public bool HepatiteCchroniquePostTransfusion { get; set; }

    public bool HepatiteBchroniquePostTransfusion { get; set; }

    public bool FracturesOsseuses { get; set; }

    public bool UlcereJambe { get; set; }

    public DateTime? DateUlcereJambe { get; set; }

    public string? SiegeUlcereJambe { get; set; }

    public string? AutresComplications { get; set; }

    public bool? LithiasesBiliaires { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
