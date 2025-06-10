using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class ChelationDouzeMoi
{
    public int PatientId { get; set; }

    public short ChelateurId { get; set; }

    public double Posologie { get; set; }

    public short Depuis { get; set; }

    public string Voie { get; set; } = null!;

    public string Observance { get; set; } = null!;

    public virtual Chelateur Chelateur { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;
}
