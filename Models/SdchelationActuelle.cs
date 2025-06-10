using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class SdchelationActuelle
{
    public int PatientId { get; set; }

    public short ChelateurId { get; set; }

    public double Posologie { get; set; }

    public string Voie { get; set; } = null!;

    public virtual Chelateur Chelateur { get; set; } = null!;

    public virtual SyndromeDrepanocytairePatient Patient { get; set; } = null!;
}
