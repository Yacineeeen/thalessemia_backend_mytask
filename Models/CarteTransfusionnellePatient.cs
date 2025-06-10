using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class CarteTransfusionnellePatient
{
    public int PatientId { get; set; }

    public string Abo { get; set; } = null!;

    public string Rhesus { get; set; } = null!;

    public string PhenotypeC { get; set; } = null!;

    public string PhenotypeE { get; set; } = null!;

    public string Kell { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;
}
