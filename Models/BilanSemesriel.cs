using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class BilanSemesriel
{
    public int IdBilansS { get; set; }

    public int IdVisite { get; set; }

    public int TailleDebout { get; set; }

    public int TailleAssis { get; set; }

    public int StadePubetaire { get; set; }

    public int GlycemieJeun { get; set; }

    public int TestCoombsDirect { get; set; }

    public string? ObservationTestCoombsDirect { get; set; }

    public int AntigeneHbs { get; set; }

    public string? ObservationAntigeneHbs { get; set; }

    public int SerologieHepatiteC { get; set; }

    public string? ObservationSerologieHepatiteC { get; set; }

    public int SerologieVih { get; set; }

    public int Ecg { get; set; }

    public virtual Visite IdVisiteNavigation { get; set; } = null!;
}
