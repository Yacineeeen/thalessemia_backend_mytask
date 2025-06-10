using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class AutresComplication
{
    public int PatientId { get; set; }

    public bool Dhtr { get; set; }

    public bool Cholecystite { get; set; }

    public bool HepatiteCchroniquePostTransfusion { get; set; }

    public bool HepatiteBchroniquePostTransfusion { get; set; }

    public bool AnomaliesSquelettiques { get; set; }

    public bool FracturesOsseuses { get; set; }

    public bool UlcereJambe { get; set; }

    public DateTime? DateUlcereJambe { get; set; }

    public string? SiegeUlcereJambe { get; set; }

    public bool Infections { get; set; }

    public bool LithiasesBiliares { get; set; }

    public bool ComplicationsNeurologiques { get; set; }

    public string? SpecifierComplicationsNeurologiques { get; set; }

    public string? AutresComplications { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
