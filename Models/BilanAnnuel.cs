using System;
using System.Collections.Generic;

namespace ThalasemiaBackEnd.Models;

public partial class BilanAnnuel
{
    public int IdBilansA { get; set; }

    public int IdVisite { get; set; }

    public int CroissanceStaturale { get; set; }

    public string? ObseravtionCroissanceStaturale { get; set; }

    public int VitesseDeCroissance { get; set; }

    public int VolumeFoie { get; set; }

    public int VolumeRate { get; set; }

    public int NombreTransfusionRecues { get; set; }

    public string? ObservationNombreTransfusionRecues { get; set; }

    public int ConsommationAnnuelleSang { get; set; }

    public string? ObseravtionConsommationAnnuelleSang { get; set; }

    public int HbPreTansfusionelle { get; set; }

    public string? ObseravtionHbPreTansfusionelle { get; set; }

    public int HbPostTansfusionelle { get; set; }

    public string? ObseravtionHbPostTansfusionelle { get; set; }

    public int ApportFer { get; set; }

    public string? ObseravtionApportFer { get; set; }

    public int AppotAnnuelFer { get; set; }

    public string? ObseravtionAppotAnnuelFer { get; set; }

    public int ObservationTraitementChelateur { get; set; }

    public int Audiogramme { get; set; }

    public int ExmenOphtalmologique { get; set; }

    public int Osteodensitometrie { get; set; }

    public int TestHyperlycemie { get; set; }

    public int TSh { get; set; }

    public int Ft4 { get; set; }

    public int Oestradiolemie { get; set; }

    public int Testoseonemie { get; set; }

    public int Calcemie { get; set; }

    public int Phosphoremie { get; set; }

    public int Pth { get; set; }

    public int VitamineD { get; set; }

    public string? ObseravtionVitamineD { get; set; }

    public int Protidemie { get; set; }

    public string? ObseravtionProtidemie { get; set; }

    public int Albuminemie { get; set; }

    public string? ObseravtiOnAlbuminemie { get; set; }

    public int Natremie { get; set; }

    public string? ObseravtionNatremie { get; set; }

    public int GammaGt { get; set; }

    public string? ObseravtionGammaGt { get; set; }

    public int Ldh { get; set; }

    public string? ObseravtionLdh { get; set; }

    public int BilirubineTotal { get; set; }

    public int BilirubineDirect { get; set; }

    public string? ObseravtionBilirubineTotalDirect { get; set; }

    public int Cupremie { get; set; }

    public string? ObseravtionCupremie { get; set; }

    public int Zincemie { get; set; }

    public string? ObseravtionZincemie { get; set; }

    public int FolatesSeriques { get; set; }

    public string? ObseravtionFolatesSeriques { get; set; }

    public int CortisolemieDeBase { get; set; }

    public int CortisolemieApresStimulation { get; set; }

    public int FonctionDistolique { get; set; }

    public int Fes { get; set; }

    public int Papdistolique { get; set; }

    public int Trv { get; set; }

    public int Pericarde { get; set; }

    public int Irmcardiaque { get; set; }

    public int Irmhepatique { get; set; }

    public int EchographieAbdominale { get; set; }

    public int Efr { get; set; }

    public int AutreExamens { get; set; }

    public string? ObservationAutreExamens { get; set; }

    public virtual Visite IdVisiteNavigation { get; set; } = null!;
}
