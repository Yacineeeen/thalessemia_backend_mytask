using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class SyndromeDrepanocytairePatient
{
    public int PatienId { get; set; }

    public string SdTypeMaladie { get; set; } = null!;

    public string? SBeta { get; set; }

    public string? Preciser { get; set; }

    public virtual Patient Patien { get; set; } = null!;

    public virtual ICollection<SdchelationActuelle> SdchelationActuelles { get; set; } = new List<SdchelationActuelle>();

    public virtual Sddiagnostic? Sddiagnostic { get; set; }

    public virtual Sdtransfusion? Sdtransfusion { get; set; }

    public virtual SdtransfusionActuelle? SdtransfusionActuelle { get; set; }

    public virtual TherapieTransfusionnelle? TherapieTransfusionnelle { get; set; }
}
