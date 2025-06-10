using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class NiveauEducation
{
    public int NiveauEducationId { get; set; }

    public string NiveauEducationDescription { get; set; } = null!;

    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();
}
