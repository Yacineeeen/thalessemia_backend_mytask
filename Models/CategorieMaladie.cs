using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class CategorieMaladie
{
    public int MaladieId { get; set; }

    public string DescriptionMaladie { get; set; } = null!;

    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();
}
