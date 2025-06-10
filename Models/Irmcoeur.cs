using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class Irmcoeur
{
    public int IrmcoeurId { get; set; }

    public int PatientId { get; set; }

    public DateTime DateIrm { get; set; }

    public double Ct2 { get; set; }

    public double ConcentrationMyocardique { get; set; }

    public double? Cr2 { get; set; }

    public virtual ComplicationCoeur Patient { get; set; } = null!;
}
