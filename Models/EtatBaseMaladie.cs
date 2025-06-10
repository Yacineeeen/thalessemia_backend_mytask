using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class EtatBaseMaladie
{
    public int PatientId { get; set; }

    public int? Volume { get; set; }

    public int? HbF { get; set; }

    public DateOnly? DatehbF { get; set; }

    public int? HbS { get; set; }

    public DateOnly? DatehbS { get; set; }

    public int? HbA { get; set; }

    public DateOnly? DatehbA { get; set; }

    public int? HbBase { get; set; }

    public int? Retic { get; set; }

    public int? Gbbase { get; set; }

    public int? Pnn { get; set; }

    public int? PlaquetteBase { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
