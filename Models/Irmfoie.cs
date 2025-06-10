using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Irmfoie
{
    public int IrmfoieId { get; set; }

    public int PatientId { get; set; }

    public DateTime DateIrm { get; set; }

    public double Ft2 { get; set; }

    public double ConcentrationHepatiqueFer { get; set; }

    public double? Fr2 { get; set; }

    public virtual ComplicationFoie Patient { get; set; } = null!;
}
