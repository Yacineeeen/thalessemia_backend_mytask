using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ThalasemiaBackEnd.Models;

public partial class Thalassemia2Context : DbContext
{
    public Thalassemia2Context()
    {
    }

    public Thalassemia2Context(DbContextOptions<Thalassemia2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<AngioIrmcerbrale> AngioIrmcerbrales { get; set; }

    public virtual DbSet<ApchelationActuelle> ApchelationActuelles { get; set; }

    public virtual DbSet<Apdiagnostic> Apdiagnostics { get; set; }

    public virtual DbSet<Aptransfusion> Aptransfusions { get; set; }

    public virtual DbSet<AptransfusionActuelle> AptransfusionActuelles { get; set; }

    public virtual DbSet<AutreAnemiesPolytransfusee> AutreAnemiesPolytransfusees { get; set; }

    public virtual DbSet<AutreInfection> AutreInfections { get; set; }

    public virtual DbSet<AutresComplication> AutresComplications { get; set; }

    public virtual DbSet<AutresComplicationsSd> AutresComplicationsSds { get; set; }

    public virtual DbSet<BilanAnnuel> BilanAnnuels { get; set; }

    public virtual DbSet<BilanSemesriel> BilanSemesriels { get; set; }

    public virtual DbSet<BilanThromobophilie> BilanThromobophilies { get; set; }

    public virtual DbSet<BilanTrimestriel> BilanTrimestriels { get; set; }

    public virtual DbSet<BilansPeriodiquePrevu> BilansPeriodiquePrevus { get; set; }

    public virtual DbSet<CarnetBilanMensuel> CarnetBilanMensuels { get; set; }

    public virtual DbSet<CarteTransfusionnel> CarteTransfusionnels { get; set; }

    public virtual DbSet<CarteTransfusionnellePatient> CarteTransfusionnellePatients { get; set; }

    public virtual DbSet<CategorieMaladie> CategorieMaladies { get; set; }

    public virtual DbSet<Chelateur> Chelateurs { get; set; }

    public virtual DbSet<Chelation> Chelations { get; set; }

    public virtual DbSet<ChelationDouzeMoi> ChelationDouzeMois { get; set; }

    public virtual DbSet<Cholecystectomie> Cholecystectomies { get; set; }

    public virtual DbSet<Complication> Complications { get; set; }

    public virtual DbSet<ComplicationAgAnemie> ComplicationAgAnemies { get; set; }

    public virtual DbSet<ComplicationAvc> ComplicationAvcs { get; set; }

    public virtual DbSet<ComplicationCoeur> ComplicationCoeurs { get; set; }

    public virtual DbSet<ComplicationCrisesDouleureuse> ComplicationCrisesDouleureuses { get; set; }

    public virtual DbSet<ComplicationDeveloppementPubertaire> ComplicationDeveloppementPubertaires { get; set; }

    public virtual DbSet<ComplicationFoie> ComplicationFoies { get; set; }

    public virtual DbSet<ComplicationGlucidique> ComplicationGlucidiques { get; set; }

    public virtual DbSet<ComplicationHypothyroidie> ComplicationHypothyroidies { get; set; }

    public virtual DbSet<ComplicationInsuffisanceSurrenalienne> ComplicationInsuffisanceSurrenaliennes { get; set; }

    public virtual DbSet<ComplicationOsteoporose> ComplicationOsteoporoses { get; set; }

    public virtual DbSet<ComplicationThoraciqueAigu> ComplicationThoraciqueAigus { get; set; }

    public virtual DbSet<EchodopplerTransc> EchodopplerTranscs { get; set; }

    public virtual DbSet<EtatBaseMaladie> EtatBaseMaladies { get; set; }

    public virtual DbSet<EvaluationRendement> EvaluationRendements { get; set; }

    public virtual DbSet<ExamenPhysique> ExamenPhysiques { get; set; }

    public virtual DbSet<FacteursRisqueAvc> FacteursRisqueAvcs { get; set; }

    public virtual DbSet<HospitalisationDepuitLaDernierVisite> HospitalisationDepuitLaDernierVisites { get; set; }

    public virtual DbSet<HospitalisationDouzeMoi> HospitalisationDouzeMois { get; set; }

    public virtual DbSet<HydroxyreaSd> HydroxyreaSds { get; set; }

    public virtual DbSet<Hydroxyuree> Hydroxyurees { get; set; }

    public virtual DbSet<InfectionMeningite> InfectionMeningites { get; set; }

    public virtual DbSet<InfectionOsteomyeliteAigue> InfectionOsteomyeliteAigues { get; set; }

    public virtual DbSet<InfectionPulmonaire> InfectionPulmonaires { get; set; }

    public virtual DbSet<Irmcoeur> Irmcoeurs { get; set; }

    public virtual DbSet<Irmfoie> Irmfoies { get; set; }

    public virtual DbSet<NiveauEducation> NiveauEducations { get; set; }

    public virtual DbSet<OrdonnancedeSortie> OrdonnancedeSorties { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<PerscriptionMedicale> PerscriptionMedicales { get; set; }

    public virtual DbSet<PlaintesFonctionnelle> PlaintesFonctionnelles { get; set; }

    public virtual DbSet<Priapisme> Priapismes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SdchelationActuelle> SdchelationActuelles { get; set; }

    public virtual DbSet<Sddiagnostic> Sddiagnostics { get; set; }

    public virtual DbSet<Sdtransfusion> Sdtransfusions { get; set; }

    public virtual DbSet<SdtransfusionActuelle> SdtransfusionActuelles { get; set; }

    public virtual DbSet<Splenectomie> Splenectomies { get; set; }

    public virtual DbSet<StchelationActuelle> StchelationActuelles { get; set; }

    public virtual DbSet<Stdiagnostic> Stdiagnostics { get; set; }

    public virtual DbSet<SttransfusionActuelle> SttransfusionActuelles { get; set; }

    public virtual DbSet<SyndromeDrepanocytairePatient> SyndromeDrepanocytairePatients { get; set; }

    public virtual DbSet<SyndromeThalassemiquePatient> SyndromeThalassemiquePatients { get; set; }

    public virtual DbSet<TherapieTransfusionnelle> TherapieTransfusionnelles { get; set; }

    public virtual DbSet<ThromboseArtereCentralRetine> ThromboseArtereCentralRetines { get; set; }

    public virtual DbSet<ThromboseRenale> ThromboseRenales { get; set; }

    public virtual DbSet<TraitementChelateurReçu> TraitementChelateurReçus { get; set; }

    public virtual DbSet<Transfusion> Transfusions { get; set; }

    public virtual DbSet<TransplantationMoelleOsseuse> TransplantationMoelleOsseuses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Visite> Visites { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=YASSINE\\MSSQLSERVER02;Database=Thalassemia2;Integrated Security=True;Encrypt=False;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Latin1_General_CI_AS");

        modelBuilder.Entity<AngioIrmcerbrale>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("AngioIRMCerbrale");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AngioIrmcerbrale1).HasColumnName("AngioIRMCerbrale");
            entity.Property(e => e.Autre).HasColumnName("autre");
            entity.Property(e => e.DateIrm).HasColumnName("DateIRM");
            entity.Property(e => e.Infarctus).HasColumnName("infarctus");
            entity.Property(e => e.PreciserInfarctus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserInfarctus");
            entity.Property(e => e.PreciserStenose)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserStenose");
            entity.Property(e => e.SansAnomalies).HasColumnName("sansAnomalies");
            entity.Property(e => e.Text)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("text");

            entity.HasOne(d => d.Patient).WithOne(p => p.AngioIrmcerbrale)
                .HasForeignKey<AngioIrmcerbrale>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AngioIRMCerbrale_Patient");
        });

        modelBuilder.Entity<ApchelationActuelle>(entity =>
        {
            entity.HasKey(e => new { e.PatientId, e.ChelateurId }).HasName("PK_APChelationActuelle_1");

            entity.ToTable("APChelationActuelle");

            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.ChelateurId).HasColumnName("chelateurID");
            entity.Property(e => e.Posologie).HasColumnName("posologie");
            entity.Property(e => e.Voie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("voie");

            entity.HasOne(d => d.Chelateur).WithMany(p => p.ApchelationActuelles)
                .HasForeignKey(d => d.ChelateurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_APChelationActuelle_Chelateur");

            entity.HasOne(d => d.Patient).WithMany(p => p.ApchelationActuelles)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_APChelationActuelle_AutreAnemiesPolytransfusees");
        });

        modelBuilder.Entity<Apdiagnostic>(entity =>
        {
            entity.HasKey(e => e.PatientId).HasName("PK_DiagnosticAP");

            entity.ToTable("APDiagnostic");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Anemie).HasColumnName("anemie");
            entity.Property(e => e.AnomaliesSquelettiques).HasColumnName("anomaliesSquelettiques");
            entity.Property(e => e.AutreTestDiagnostique)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("autreTestDiagnostique");
            entity.Property(e => e.AutresCirconstances).HasColumnName("autresCirconstances");
            entity.Property(e => e.DysmorphieFaciale).HasColumnName("dysmorphieFaciale");
            entity.Property(e => e.ElectrophoreseAvantPremiereTransfusion).HasColumnName("electrophoreseAvantPremiereTransfusion");
            entity.Property(e => e.Ferritine).HasColumnName("ferritine");
            entity.Property(e => e.Hemoglobine).HasColumnName("hemoglobine");
            entity.Property(e => e.Hepatomegalie).HasColumnName("hepatomegalie");
            entity.Property(e => e.Jaundice).HasColumnName("jaundice");
            entity.Property(e => e.NbrGlobulesBlancs).HasColumnName("nbrGlobulesBlancs");
            entity.Property(e => e.Poids).HasColumnName("poids");
            entity.Property(e => e.Specification)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("specification");
            entity.Property(e => e.Splenomegalie).HasColumnName("splenomegalie");
            entity.Property(e => e.SplenomegalieCourant).HasColumnName("splenomegalieCourant");
            entity.Property(e => e.Taille).HasColumnName("taille");
            entity.Property(e => e.TauxPlaquette).HasColumnName("tauxPlaquette");

            entity.HasOne(d => d.Patient).WithOne(p => p.Apdiagnostic)
                .HasForeignKey<Apdiagnostic>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_APDiagnostic_AutreAnemiesPolytransfusees");
        });

        modelBuilder.Entity<Aptransfusion>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("APTransfusion");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AgePremiereTransfusion).HasColumnName("agePremiereTransfusion");
            entity.Property(e => e.AvgVolumeTransfusion12mois).HasColumnName("avgVolumeTransfusion12mois");
            entity.Property(e => e.Cg).HasColumnName("CG");
            entity.Property(e => e.DernierRai)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("dernierRAI");
            entity.Property(e => e.NbrTansfusionTotal).HasColumnName("nbrTansfusionTotal");
            entity.Property(e => e.NbrTransfusion12mois).HasColumnName("nbrTransfusion12mois");
            entity.Property(e => e.ReactionTransfusion).HasColumnName("reactionTransfusion");
            entity.Property(e => e.SpecificationDernierRai)
                .IsUnicode(false)
                .HasColumnName("specificationDernierRai");
            entity.Property(e => e.SpecificationReactionTransfusion)
                .IsUnicode(false)
                .HasColumnName("specificationReactionTransfusion");
            entity.Property(e => e.Transfusion12mois).HasColumnName("transfusion12mois");

            entity.HasOne(d => d.Patient).WithOne(p => p.Aptransfusion)
                .HasForeignKey<Aptransfusion>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transfusion_AutreAnemiesPolytransfusees");
        });

        modelBuilder.Entity<AptransfusionActuelle>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("APTransfusionActuelle");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.DateDerniere).HasColumnName("dateDerniere");
            entity.Property(e => e.Volume).HasColumnName("volume");

            entity.HasOne(d => d.Patient).WithOne(p => p.AptransfusionActuelle)
                .HasForeignKey<AptransfusionActuelle>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransfusionActuelle_AutreAnemiesPolytransfusees");
        });

        modelBuilder.Entity<AutreAnemiesPolytransfusee>(entity =>
        {
            entity.HasKey(e => e.PatienId);

            entity.Property(e => e.PatienId)
                .ValueGeneratedNever()
                .HasColumnName("patienID");
            entity.Property(e => e.DiagnosticPrecis)
                .IsUnicode(false)
                .HasColumnName("diagnosticPrecis");
            entity.Property(e => e.GroupePathologie)
                .IsUnicode(false)
                .HasColumnName("groupePathologie");
            entity.Property(e => e.Mutation).IsUnicode(false);

            entity.HasOne(d => d.Patien).WithOne(p => p.AutreAnemiesPolytransfusee)
                .HasForeignKey<AutreAnemiesPolytransfusee>(d => d.PatienId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AutreAnemiesPolytransfusees_Patient");
        });

        modelBuilder.Entity<AutreInfection>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("autreInfection");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AutreInfection1).HasColumnName("autreInfection");
            entity.Property(e => e.Preciser)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("preciser");

            entity.HasOne(d => d.Patient).WithOne(p => p.AutreInfection)
                .HasForeignKey<AutreInfection>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_autreInfection_Patient");
        });

        modelBuilder.Entity<AutresComplication>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AnomaliesSquelettiques).HasColumnName("anomaliesSquelettiques");
            entity.Property(e => e.AutresComplications)
                .IsUnicode(false)
                .HasColumnName("autresComplications");
            entity.Property(e => e.Cholecystite).HasColumnName("cholecystite");
            entity.Property(e => e.ComplicationsNeurologiques).HasColumnName("complicationsNeurologiques");
            entity.Property(e => e.DateUlcereJambe)
                .HasColumnType("datetime")
                .HasColumnName("dateUlcereJambe");
            entity.Property(e => e.Dhtr).HasColumnName("DHTR");
            entity.Property(e => e.FracturesOsseuses).HasColumnName("fracturesOsseuses");
            entity.Property(e => e.HepatiteBchroniquePostTransfusion).HasColumnName("hepatiteBchroniquePostTransfusion");
            entity.Property(e => e.HepatiteCchroniquePostTransfusion).HasColumnName("hepatiteCchroniquePostTransfusion");
            entity.Property(e => e.Infections).HasColumnName("infections");
            entity.Property(e => e.LithiasesBiliares).HasColumnName("lithiasesBiliares");
            entity.Property(e => e.SiegeUlcereJambe)
                .IsUnicode(false)
                .HasColumnName("siegeUlcereJambe");
            entity.Property(e => e.SpecifierComplicationsNeurologiques)
                .IsUnicode(false)
                .HasColumnName("specifierComplicationsNeurologiques");
            entity.Property(e => e.UlcereJambe).HasColumnName("ulcereJambe");

            entity.HasOne(d => d.Patient).WithOne(p => p.AutresComplication)
                .HasForeignKey<AutresComplication>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AutresComplications_Patient");
        });

        modelBuilder.Entity<AutresComplicationsSd>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("AutresComplicationsSD");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AutresComplications)
                .IsUnicode(false)
                .HasColumnName("autresComplications");
            entity.Property(e => e.Cholecystite).HasColumnName("cholecystite");
            entity.Property(e => e.DateUlcereJambe)
                .HasColumnType("datetime")
                .HasColumnName("dateUlcereJambe");
            entity.Property(e => e.Dhtr).HasColumnName("DHTR");
            entity.Property(e => e.FracturesOsseuses).HasColumnName("fracturesOsseuses");
            entity.Property(e => e.HepatiteBchroniquePostTransfusion).HasColumnName("hepatiteBchroniquePostTransfusion");
            entity.Property(e => e.HepatiteCchroniquePostTransfusion).HasColumnName("hepatiteCchroniquePostTransfusion");
            entity.Property(e => e.LithiasesBiliaires).HasColumnName("lithiasesBiliaires");
            entity.Property(e => e.SiegeUlcereJambe)
                .IsUnicode(false)
                .HasColumnName("siegeUlcereJambe");
            entity.Property(e => e.UlcereJambe).HasColumnName("ulcereJambe");

            entity.HasOne(d => d.Patient).WithOne(p => p.AutresComplicationsSd)
                .HasForeignKey<AutresComplicationsSd>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AutresComplicationsSD_Patient");
        });

        modelBuilder.Entity<BilanAnnuel>(entity =>
        {
            entity.HasKey(e => e.IdBilansA);

            entity.ToTable("BilanAnnuel");

            entity.Property(e => e.IdBilansA).HasColumnName("idBilansA");
            entity.Property(e => e.Albuminemie).HasColumnName("albuminemie");
            entity.Property(e => e.ApportFer).HasColumnName("apportFer");
            entity.Property(e => e.AppotAnnuelFer).HasColumnName("appotAnnuelFer");
            entity.Property(e => e.Audiogramme).HasColumnName("audiogramme");
            entity.Property(e => e.ConsommationAnnuelleSang).HasColumnName("consommationAnnuelleSang");
            entity.Property(e => e.CroissanceStaturale).HasColumnName("croissanceStaturale");
            entity.Property(e => e.Cupremie).HasColumnName("cupremie");
            entity.Property(e => e.EchographieAbdominale).HasColumnName("echographieAbdominale");
            entity.Property(e => e.Efr).HasColumnName("EFR");
            entity.Property(e => e.Fes).HasColumnName("FES");
            entity.Property(e => e.FolatesSeriques).HasColumnName("folatesSeriques");
            entity.Property(e => e.FonctionDistolique).HasColumnName("fonctionDistolique");
            entity.Property(e => e.Ft4).HasColumnName("FT4");
            entity.Property(e => e.GammaGt).HasColumnName("GammaGT");
            entity.Property(e => e.IdVisite).HasColumnName("idVisite");
            entity.Property(e => e.Irmcardiaque).HasColumnName("IRMcardiaque");
            entity.Property(e => e.Irmhepatique).HasColumnName("IRMhepatique");
            entity.Property(e => e.Ldh).HasColumnName("LDH");
            entity.Property(e => e.Natremie).HasColumnName("natremie");
            entity.Property(e => e.ObseravtiOnAlbuminemie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Obseravti onAlbuminemie");
            entity.Property(e => e.ObseravtionApportFer)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionAppotAnnuelFer)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionBilirubineTotalDirect)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionConsommationAnnuelleSang)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionCroissanceStaturale)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionCupremie)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionFolatesSeriques)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionGammaGt)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ObseravtionGammaGT");
            entity.Property(e => e.ObseravtionHbPostTansfusionelle)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionHbPreTansfusionelle)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionLdh)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ObseravtionLDH");
            entity.Property(e => e.ObseravtionNatremie)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionProtidemie)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionVitamineD)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObseravtionZincemie)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObservationAutreExamens)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObservationNombreTransfusionRecues)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObservationTraitementChelateur).HasColumnName("observationTraitementChelateur");
            entity.Property(e => e.Osteodensitometrie).HasColumnName("osteodensitometrie");
            entity.Property(e => e.Papdistolique).HasColumnName("PAPdistolique");
            entity.Property(e => e.Pericarde).HasColumnName("pericarde");
            entity.Property(e => e.Phosphoremie).HasColumnName("phosphoremie");
            entity.Property(e => e.Protidemie).HasColumnName("protidemie");
            entity.Property(e => e.Pth).HasColumnName("PTH");
            entity.Property(e => e.TSh).HasColumnName("tSH");
            entity.Property(e => e.TestHyperlycemie).HasColumnName("testHyperlycemie");
            entity.Property(e => e.Testoseonemie).HasColumnName("testoseonemie");
            entity.Property(e => e.Trv).HasColumnName("TRV");
            entity.Property(e => e.VitamineD).HasColumnName("vitamineD");
            entity.Property(e => e.VitesseDeCroissance).HasColumnName("vitesseDeCroissance");
            entity.Property(e => e.VolumeFoie).HasColumnName("volumeFoie");
            entity.Property(e => e.VolumeRate).HasColumnName("volumeRate");
            entity.Property(e => e.Zincemie).HasColumnName("zincemie");

            entity.HasOne(d => d.IdVisiteNavigation).WithMany(p => p.BilanAnnuels)
                .HasForeignKey(d => d.IdVisite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BilanAnnuel_Visite");
        });

        modelBuilder.Entity<BilanSemesriel>(entity =>
        {
            entity.HasKey(e => e.IdBilansS);

            entity.ToTable("BilanSemesriel");

            entity.Property(e => e.IdBilansS).HasColumnName("idBilansS");
            entity.Property(e => e.AntigeneHbs).HasColumnName("antigeneHBS");
            entity.Property(e => e.Ecg).HasColumnName("ECG");
            entity.Property(e => e.GlycemieJeun).HasColumnName("glycemieJeun");
            entity.Property(e => e.IdVisite).HasColumnName("idVisite");
            entity.Property(e => e.ObservationAntigeneHbs)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("observationAntigeneHBS");
            entity.Property(e => e.ObservationSerologieHepatiteC)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("observationSerologieHepatiteC");
            entity.Property(e => e.ObservationTestCoombsDirect)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("observationTestCoombsDirect");
            entity.Property(e => e.SerologieHepatiteC).HasColumnName("serologieHepatiteC");
            entity.Property(e => e.SerologieVih).HasColumnName("serologieVIH");
            entity.Property(e => e.StadePubetaire).HasColumnName("stadePubetaire");
            entity.Property(e => e.TailleAssis).HasColumnName("tailleAssis");
            entity.Property(e => e.TailleDebout).HasColumnName("tailleDebout");
            entity.Property(e => e.TestCoombsDirect).HasColumnName("testCoombsDirect");

            entity.HasOne(d => d.IdVisiteNavigation).WithMany(p => p.BilanSemesriels)
                .HasForeignKey(d => d.IdVisite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BilanSemesriel_Visite");
        });

        modelBuilder.Entity<BilanThromobophilie>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("BilanThromobophilie");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AntiThrombineIii).HasColumnName("antiThrombineIII");
            entity.Property(e => e.Autre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("autre");
            entity.Property(e => e.ProteineC).HasColumnName("proteineC");
            entity.Property(e => e.ProteineS).HasColumnName("proteineS");
            entity.Property(e => e.ResistanceProtC).HasColumnName("resistanceProtC");

            entity.HasOne(d => d.Patient).WithOne(p => p.BilanThromobophilie)
                .HasForeignKey<BilanThromobophilie>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BilanThromobophilie_Patient");
        });

        modelBuilder.Entity<BilanTrimestriel>(entity =>
        {
            entity.HasKey(e => e.IdBilansT);

            entity.ToTable("BilanTrimestriel");

            entity.Property(e => e.IdBilansT).HasColumnName("idBilansT");
            entity.Property(e => e.Alat).HasColumnName("alat");
            entity.Property(e => e.Asat).HasColumnName("asat");
            entity.Property(e => e.CreatinineSerique).HasColumnName("creatinineSerique");
            entity.Property(e => e.Ferrtine).HasColumnName("ferrtine");
            entity.Property(e => e.Glycerie).HasColumnName("glycerie");
            entity.Property(e => e.IdVisite).HasColumnName("idVisite");
            entity.Property(e => e.Microalbuminurie).HasColumnName("microalbuminurie");
            entity.Property(e => e.ObservationCreatinie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("observationCreatinie");
            entity.Property(e => e.ObservationFerritine)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("observationFerritine");
            entity.Property(e => e.ObservationMicroalb)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("observationMicroalb");
            entity.Property(e => e.ObservationPoid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("observationPoid");
            entity.Property(e => e.Poid).HasColumnName("poid");
            entity.Property(e => e.Proteinurie).HasColumnName("proteinurie");

            entity.HasOne(d => d.IdVisiteNavigation).WithMany(p => p.BilanTrimestriels)
                .HasForeignKey(d => d.IdVisite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BilanTrimestriel_Visite");
        });

        modelBuilder.Entity<BilansPeriodiquePrevu>(entity =>
        {
            entity.HasKey(e => e.IdBilansPrevus);

            entity.Property(e => e.IdBilansPrevus).HasColumnName("idBilansPrevus");
            entity.Property(e => e.AutrebilanPrevus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("autrebilanPrevus");
            entity.Property(e => e.BilanPrevus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("bilanPrevus");
            entity.Property(e => e.IdVisite).HasColumnName("idVisite");
            entity.Property(e => e.ProchainRendezVous).HasColumnName("prochainRendezVous");

            entity.HasOne(d => d.IdVisiteNavigation).WithMany(p => p.BilansPeriodiquePrevus)
                .HasForeignKey(d => d.IdVisite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BilansPeriodiquePrevus_Visite");
        });

        modelBuilder.Entity<CarnetBilanMensuel>(entity =>
        {
            entity.HasKey(e => e.IdBilan);

            entity.ToTable("CarnetBilanMensuel");

            entity.Property(e => e.IdBilan).HasColumnName("idBilan");
            entity.Property(e => e.AutreExamen)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("autreExamen");
            entity.Property(e => e.Chh).HasColumnName("CHH");
            entity.Property(e => e.CreatinineSerique).HasColumnName("creatinineSerique");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Glycémie).HasColumnName("glycémie");
            entity.Property(e => e.Hb).HasColumnName("hb");
            entity.Property(e => e.IdVisite).HasColumnName("idVisite");
            entity.Property(e => e.Ldh).HasColumnName("LDH");
            entity.Property(e => e.Plaquette).HasColumnName("plaquette");
            entity.Property(e => e.Pnn).HasColumnName("pnn");
            entity.Property(e => e.PostTransfusionalHb).HasColumnName("postTransfusionalHB");
            entity.Property(e => e.ReactionTransfusionnelle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("reactionTransfusionnelle");
            entity.Property(e => e.Reticulocytes).HasColumnName("reticulocytes");
            entity.Property(e => e.VolumeTransfused).HasColumnName("volumeTransfused");

            entity.HasOne(d => d.IdVisiteNavigation).WithMany(p => p.CarnetBilanMensuels)
                .HasForeignKey(d => d.IdVisite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CarnetBilanMensuel_Visite");
        });

        modelBuilder.Entity<CarteTransfusionnel>(entity =>
        {
            entity.HasKey(e => e.CarteId);

            entity.ToTable("CarteTransfusionnel");

            entity.Property(e => e.CarteId).HasColumnName("carteID");
            entity.Property(e => e.Chh).HasColumnName("CHH");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Hb).HasColumnName("hb");
            entity.Property(e => e.NbVisite).HasColumnName("nbVisite");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.Plaquette).HasColumnName("plaquette");
            entity.Property(e => e.Pnn).HasColumnName("pnn");
            entity.Property(e => e.PostTransfusionalHb).HasColumnName("postTransfusionalHB");
            entity.Property(e => e.ReactionTransfusionnelle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("reactionTransfusionnelle");
            entity.Property(e => e.Reticulocytes).HasColumnName("reticulocytes");
            entity.Property(e => e.VolumeTransfused).HasColumnName("volumeTransfused");

            entity.HasOne(d => d.Patient).WithMany(p => p.CarteTransfusionnels)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CarteTransfusionnel_Patient");
        });

        modelBuilder.Entity<CarteTransfusionnellePatient>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("CarteTransfusionnellePatient");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Abo)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ABO");
            entity.Property(e => e.Kell)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("kell");
            entity.Property(e => e.PhenotypeC)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("phenotypeC");
            entity.Property(e => e.PhenotypeE)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("phenotypeE");
            entity.Property(e => e.Rhesus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rhesus");

            entity.HasOne(d => d.Patient).WithOne(p => p.CarteTransfusionnellePatient)
                .HasForeignKey<CarteTransfusionnellePatient>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CarteTransfusionnellePatient_Patient");
        });

        modelBuilder.Entity<CategorieMaladie>(entity =>
        {
            entity.HasKey(e => e.MaladieId);

            entity.ToTable("CategorieMaladie");

            entity.Property(e => e.MaladieId).HasColumnName("maladieID");
            entity.Property(e => e.DescriptionMaladie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("descriptionMaladie");
        });

        modelBuilder.Entity<Chelateur>(entity =>
        {
            entity.ToTable("Chelateur");

            entity.Property(e => e.ChelateurId)
                .ValueGeneratedNever()
                .HasColumnName("chelateurID");
            entity.Property(e => e.NomChelateur)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nomChelateur");
        });

        modelBuilder.Entity<Chelation>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("Chelation");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Chelateur12mois).HasColumnName("chelateur12mois");
            entity.Property(e => e.Chelation1).HasColumnName("chelation");
            entity.Property(e => e.DureeTraitement).HasColumnName("dureeTraitement");
            entity.Property(e => e.Ferritinemie12mois).HasColumnName("ferritinemie12mois");

            entity.HasOne(d => d.Patient).WithOne(p => p.Chelation)
                .HasForeignKey<Chelation>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chelation_Patient");
        });

        modelBuilder.Entity<ChelationDouzeMoi>(entity =>
        {
            entity.HasKey(e => new { e.PatientId, e.ChelateurId }).HasName("PK_ChelationDouzeMois_1");

            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.ChelateurId).HasColumnName("chelateurID");
            entity.Property(e => e.Depuis).HasColumnName("depuis");
            entity.Property(e => e.Observance)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("observance");
            entity.Property(e => e.Posologie).HasColumnName("posologie");
            entity.Property(e => e.Voie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("voie");

            entity.HasOne(d => d.Chelateur).WithMany(p => p.ChelationDouzeMois)
                .HasForeignKey(d => d.ChelateurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChelationDouzeMois_Chelateur");

            entity.HasOne(d => d.Patient).WithMany(p => p.ChelationDouzeMois)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChelationDouzeMois_Patient");
        });

        modelBuilder.Entity<Cholecystectomie>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("Cholecystectomie");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Cholecystectomie1).HasColumnName("cholecystectomie");

            entity.HasOne(d => d.Patient).WithOne(p => p.Cholecystectomie)
                .HasForeignKey<Cholecystectomie>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cholecystectomie_Patient");
        });

        modelBuilder.Entity<Complication>(entity =>
        {
            entity.HasKey(e => e.PatienId);

            entity.ToTable("Complication");

            entity.Property(e => e.PatienId)
                .ValueGeneratedNever()
                .HasColumnName("patienID");
            entity.Property(e => e.RetardCroissance).HasColumnName("retardCroissance");

            entity.HasOne(d => d.Patien).WithOne(p => p.Complication)
                .HasForeignKey<Complication>(d => d.PatienId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Complication_Patient");
        });

        modelBuilder.Entity<ComplicationAgAnemie>(entity =>
        {
            entity.HasKey(e => new { e.IdAgAnemie, e.PatientId });

            entity.ToTable("ComplicationAgAnemie");

            entity.Property(e => e.IdAgAnemie)
                .ValueGeneratedOnAdd()
                .HasColumnName("idAgAnemie");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.AggravationAnemie).HasColumnName("aggravationAnemie");
            entity.Property(e => e.AggravationIctere).HasColumnName("aggravationIctere");
            entity.Property(e => e.AggravationPaleur).HasColumnName("aggravationPaleur");
            entity.Property(e => e.AntalgiquePallierIi).HasColumnName("antalgiquePallierII");
            entity.Property(e => e.AntalgiquePallierIii).HasColumnName("antalgiquePallierIII");
            entity.Property(e => e.AntalgiquesPalliesI).HasColumnName("antalgiquesPalliesI");
            entity.Property(e => e.AugmentationVolumeRate).HasColumnName("augmentationVolumeRate");
            entity.Property(e => e.Autre).HasColumnName("autre");
            entity.Property(e => e.AutreTraitement).HasColumnName("autreTraitement");
            entity.Property(e => e.DiagnosticPresume)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("diagnosticPresume");
            entity.Property(e => e.Fievre).HasColumnName("fievre");
            entity.Property(e => e.Hemogramme).HasColumnName("hemogramme");
            entity.Property(e => e.HyperhydratationIv).HasColumnName("hyperhydratationIV");
            entity.Property(e => e.HyperhydratationPerso).HasColumnName("hyperhydratationPerso");
            entity.Property(e => e.LieuHospitalisation)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("lieuHospitalisation");
            entity.Property(e => e.Plaquettes).HasColumnName("plaquettes");
            entity.Property(e => e.PreciserAutre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutre");
            entity.Property(e => e.PreciserAutreTraitement)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutreTraitement");
            entity.Property(e => e.PreciserAvr).HasColumnName("preciserAVR");
            entity.Property(e => e.Recticulocytes).HasColumnName("recticulocytes");
            entity.Property(e => e.SigneChoc).HasColumnName("signeChoc");
            entity.Property(e => e.TransfusionSimple).HasColumnName("transfusionSimple");
            entity.Property(e => e.UrinesPlusFoncee).HasColumnName("urinesPlusFoncee");

            entity.HasOne(d => d.Patient).WithMany(p => p.ComplicationAgAnemies)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplicationAgAnemie_Patient");
        });

        modelBuilder.Entity<ComplicationAvc>(entity =>
        {
            entity.HasKey(e => new { e.IdAvc, e.PatientId });

            entity.ToTable("ComplicationAVC");

            entity.Property(e => e.IdAvc)
                .ValueGeneratedOnAdd()
                .HasColumnName("idAVC");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.AngioIrm).HasColumnName("angioIRM");
            entity.Property(e => e.AntalgiquePallierIi).HasColumnName("antalgiquePallierII");
            entity.Property(e => e.AntalgiquePallierIii).HasColumnName("antalgiquePallierIII");
            entity.Property(e => e.AntalgiquesPalliesI).HasColumnName("antalgiquesPalliesI");
            entity.Property(e => e.Autre).HasColumnName("autre");
            entity.Property(e => e.AutreTraitement).HasColumnName("autreTraitement");
            entity.Property(e => e.Avc).HasColumnName("avc");
            entity.Property(e => e.Convulsions).HasColumnName("convulsions");
            entity.Property(e => e.DeficitMoteur).HasColumnName("deficitMoteur");
            entity.Property(e => e.EchangeTransfusionnel).HasColumnName("echangeTransfusionnel");
            entity.Property(e => e.Fievre).HasColumnName("fievre");
            entity.Property(e => e.HyperhydratationIv).HasColumnName("hyperhydratationIV");
            entity.Property(e => e.HyperhydratationPerso).HasColumnName("hyperhydratationPerso");
            entity.Property(e => e.LieuHospitalisation)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("lieuHospitalisation");
            entity.Property(e => e.PreciserAutre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutre");
            entity.Property(e => e.PreciserAutreTraitement)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutreTraitement");
            entity.Property(e => e.PreciserSequelles)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserSequelles");
            entity.Property(e => e.ResultatIrm)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("resultatIRM");
            entity.Property(e => e.ResultatTdm)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("resultatTDM");
            entity.Property(e => e.Sequelles).HasColumnName("sequelles");
            entity.Property(e => e.TdmCerebrale).HasColumnName("tdmCerebrale");
            entity.Property(e => e.TransfusionSimple).HasColumnName("transfusionSimple");
            entity.Property(e => e.TroublesDeLaConscience).HasColumnName("troublesDeLaConscience");

            entity.HasOne(d => d.Patient).WithMany(p => p.ComplicationAvcs)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplicationAVC_Patient");
        });

        modelBuilder.Entity<ComplicationCoeur>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("ComplicationCoeur");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.ArretCardiaque).HasColumnName("arretCardiaque");
            entity.Property(e => e.AutresAnomaliesEchographiques).HasColumnName("autresAnomaliesEchographiques");
            entity.Property(e => e.DateEchocardiographie)
                .HasColumnType("datetime")
                .HasColumnName("dateEchocardiographie");
            entity.Property(e => e.Echocardiographie).HasColumnName("echocardiographie");
            entity.Property(e => e.Electrocardiogram).HasColumnName("electrocardiogram");
            entity.Property(e => e.ElectrocardiogramAbnormal).HasColumnName("electrocardiogramAbnormal");
            entity.Property(e => e.ExplorationsCardiaquesAutre).HasColumnName("explorationsCardiaquesAutre");
            entity.Property(e => e.FractionEjectionSystoliqueGauche).HasColumnName("fractionEjectionSystoliqueGauche");
            entity.Property(e => e.Irmcardiaque).HasColumnName("IRMcardiaque");
            entity.Property(e => e.Préciser)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("préciser");
            entity.Property(e => e.PréciserAutre)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("préciserAutre");
            entity.Property(e => e.SignesCardiomypathy).HasColumnName("signesCardiomypathy");
            entity.Property(e => e.SignesHtap).HasColumnName("signesHTAP");

            entity.HasOne(d => d.Patient).WithOne(p => p.ComplicationCoeur)
                .HasForeignKey<ComplicationCoeur>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplicationCoeur_Patient");
        });

        modelBuilder.Entity<ComplicationCrisesDouleureuse>(entity =>
        {
            entity.HasKey(e => new { e.IdCrisesDouleureuse, e.PatientId });

            entity.ToTable("ComplicationCrisesDouleureuse");

            entity.Property(e => e.IdCrisesDouleureuse)
                .ValueGeneratedOnAdd()
                .HasColumnName("idCrisesDouleureuse");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.AntalgiquesPalliersI).HasColumnName("antalgiquesPalliersI");
            entity.Property(e => e.AntalgiquesPalliersIi).HasColumnName("antalgiquesPalliersII");
            entity.Property(e => e.AntalgiquesPalliersIii).HasColumnName("antalgiquesPalliersIII");
            entity.Property(e => e.ConclusionAuxUrgence).HasColumnName("conclusionAuxUrgence");
            entity.Property(e => e.EchangeTransfusionnel).HasColumnName("echangeTransfusionnel");
            entity.Property(e => e.Hospitalisation).HasColumnName("hospitalisation");
            entity.Property(e => e.HyperhydratationIv).HasColumnName("hyperhydratationIV");
            entity.Property(e => e.HyperhydratationPerso).HasColumnName("hyperhydratationPerso");
            entity.Property(e => e.Siege)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("siege");
            entity.Property(e => e.TransfusionSimple).HasColumnName("transfusionSimple");

            entity.HasOne(d => d.Patient).WithMany(p => p.ComplicationCrisesDouleureuses)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplicationCrisesDouleureuse_Patient");
        });

        modelBuilder.Entity<ComplicationDeveloppementPubertaire>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("ComplicationDeveloppementPubertaire");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Puberte)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("puberte");
            entity.Property(e => e.RetardCroissance).HasColumnName("retardCroissance");
            entity.Property(e => e.SpecifierTraitementHormonal)
                .IsUnicode(false)
                .HasColumnName("specifierTraitementHormonal");
            entity.Property(e => e.TraitementHormonalAuCoursSuivi).HasColumnName("traitementHormonalAuCoursSuivi");

            entity.HasOne(d => d.Patient).WithOne(p => p.ComplicationDeveloppementPubertaire)
                .HasForeignKey<ComplicationDeveloppementPubertaire>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplicationDeveloppementPubertaire_Patient");
        });

        modelBuilder.Entity<ComplicationFoie>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("ComplicationFoie");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.ExplorationHepatiqueAutre)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Fibrotest).HasColumnName("fibrotest");
            entity.Property(e => e.Hepatomegaly).HasColumnName("hepatomegaly");
            entity.Property(e => e.Irmhepatique).HasColumnName("IRMhepatique");
            entity.Property(e => e.Preciser)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciser");
            entity.Property(e => e.PreciserExploration)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserExploration");

            entity.HasOne(d => d.Patient).WithOne(p => p.ComplicationFoie)
                .HasForeignKey<ComplicationFoie>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplicationFoie_Patient");
        });

        modelBuilder.Entity<ComplicationGlucidique>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("ComplicationGlucidique");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AgeApparitionAnomaliesGlucidique).HasColumnName("ageApparitionAnomaliesGlucidique");
            entity.Property(e => e.AnomalieGlucidiqueAuCoursSuivi)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("anomalieGlucidiqueAuCoursSuivi");
            entity.Property(e => e.AnomaliesGlucidiquesActuel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("anomaliesGlucidiquesActuel");
            entity.Property(e => e.EvalutionAnomalieGlucidique)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("evalutionAnomalieGlucidique");
            entity.Property(e => e.MedicamentAntidiabetiqueActuel)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("medicamentAntidiabetiqueActuel");
            entity.Property(e => e.NecessiteMedicamentAntiDiabetique)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("necessiteMedicamentAntiDiabetique");

            entity.HasOne(d => d.Patient).WithOne(p => p.ComplicationGlucidique)
                .HasForeignKey<ComplicationGlucidique>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplicationGlucidique_Patient");
        });

        modelBuilder.Entity<ComplicationHypothyroidie>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("ComplicationHypothyroidie");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AgeApparitionHypothyroidie).HasColumnName("ageApparitionHypothyroidie");
            entity.Property(e => e.Hypothyroidie).HasColumnName("hypothyroidie");
            entity.Property(e => e.Specification)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("specification");
            entity.Property(e => e.TraitementHypothyroidie).HasColumnName("traitementHypothyroidie");

            entity.HasOne(d => d.Patient).WithOne(p => p.ComplicationHypothyroidie)
                .HasForeignKey<ComplicationHypothyroidie>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplicationHypothyroidie_Patient");
        });

        modelBuilder.Entity<ComplicationInsuffisanceSurrenalienne>(entity =>
        {
            entity.HasKey(e => e.PatientId).HasName("PK_ComplicationinSuffisanceSurrenalienne");

            entity.ToTable("ComplicationInsuffisanceSurrenalienne");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AgeApparition).HasColumnName("ageApparition");
            entity.Property(e => e.InsuffisanceSurrenalienne).HasColumnName("insuffisanceSurrenalienne");
            entity.Property(e => e.Specification)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("specification");
            entity.Property(e => e.Traitment).HasColumnName("traitment");

            entity.HasOne(d => d.Patient).WithOne(p => p.ComplicationInsuffisanceSurrenalienne)
                .HasForeignKey<ComplicationInsuffisanceSurrenalienne>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplicationInsuffisanceSurrenalienne_Patient");
        });

        modelBuilder.Entity<ComplicationOsteoporose>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("ComplicationOsteoporose");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AgeApparition).HasColumnName("ageApparition");
            entity.Property(e => e.Evolution)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("evolution");
            entity.Property(e => e.SpecifierTraitement)
                .IsUnicode(false)
                .HasColumnName("specifierTraitement");
            entity.Property(e => e.Traitement).HasColumnName("traitement");

            entity.HasOne(d => d.Patient).WithOne(p => p.ComplicationOsteoporose)
                .HasForeignKey<ComplicationOsteoporose>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplicationOsteoporose_Patient");
        });

        modelBuilder.Entity<ComplicationThoraciqueAigu>(entity =>
        {
            entity.HasKey(e => new { e.IdThoraciqueAigu, e.PatientId });

            entity.ToTable("ComplicationThoraciqueAigu");

            entity.Property(e => e.IdThoraciqueAigu)
                .ValueGeneratedOnAdd()
                .HasColumnName("idThoraciqueAigu");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.AntalgiquePallierIi).HasColumnName("antalgiquePallierII");
            entity.Property(e => e.AntalgiquePallierIii).HasColumnName("antalgiquePallierIII");
            entity.Property(e => e.AntalgiquesPalliesI).HasColumnName("antalgiquesPalliesI");
            entity.Property(e => e.Autre).HasColumnName("autre");
            entity.Property(e => e.Desturation).HasColumnName("desturation");
            entity.Property(e => e.DouleurThoraciques).HasColumnName("douleurThoraciques");
            entity.Property(e => e.DureeAntibiotherapie).HasColumnName("dureeAntibiotherapie");
            entity.Property(e => e.Dyspnee).HasColumnName("dyspnee");
            entity.Property(e => e.EchangeTransfusionnel).HasColumnName("echangeTransfusionnel");
            entity.Property(e => e.Fievre).HasColumnName("fievre");
            entity.Property(e => e.FoyerRadiologique).HasColumnName("foyerRadiologique");
            entity.Property(e => e.GemeIsole).HasColumnName("gemeIsole");
            entity.Property(e => e.HyperhydratationIv).HasColumnName("hyperhydratationIV");
            entity.Property(e => e.HyperhydratationPerso).HasColumnName("hyperhydratationPerso");
            entity.Property(e => e.LieuHospitalisation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("lieuHospitalisation");
            entity.Property(e => e.PreciserAutre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutre");
            entity.Property(e => e.Siege)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("siege");
            entity.Property(e => e.ThoraciqueAigu).HasColumnName("thoraciqueAigu");
            entity.Property(e => e.TransfusionSimple).HasColumnName("transfusionSimple");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("type");
            entity.Property(e => e.TypeAntibiotherapie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("typeAntibiotherapie");

            entity.HasOne(d => d.Patient).WithMany(p => p.ComplicationThoraciqueAigus)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplicationThoraciqueAigu_Patient");
        });

        modelBuilder.Entity<EchodopplerTransc>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("echodopplerTransc");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.DateEdtc).HasColumnName("dateEDTC");
            entity.Property(e => e.EchodopplerTransc1).HasColumnName("echodopplerTransc");
            entity.Property(e => e.Edtc).HasColumnName("edtc");
            entity.Property(e => e.PreciserStenose)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserStenose");
            entity.Property(e => e.ResEdtc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("resEDTC");

            entity.HasOne(d => d.Patient).WithOne(p => p.EchodopplerTransc)
                .HasForeignKey<EchodopplerTransc>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_echodopplerTransc_Patient");
        });

        modelBuilder.Entity<EtatBaseMaladie>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("EtatBaseMaladie");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.DatehbA).HasColumnName("datehbA");
            entity.Property(e => e.DatehbF).HasColumnName("datehbF");
            entity.Property(e => e.DatehbS).HasColumnName("datehbS");
            entity.Property(e => e.Gbbase).HasColumnName("GBBAse");
            entity.Property(e => e.HbA).HasColumnName("hbA");
            entity.Property(e => e.HbBase).HasColumnName("hbBAse");
            entity.Property(e => e.HbF).HasColumnName("hbF");
            entity.Property(e => e.HbS).HasColumnName("hbS");
            entity.Property(e => e.PlaquetteBase).HasColumnName("PlaquetteBAse");
            entity.Property(e => e.Pnn).HasColumnName("PNN");
            entity.Property(e => e.Retic).HasColumnName("retic");
            entity.Property(e => e.Volume).HasColumnName("volume");

            entity.HasOne(d => d.Patient).WithOne(p => p.EtatBaseMaladie)
                .HasForeignKey<EtatBaseMaladie>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EtatBaseMaladie_Patient");
        });

        modelBuilder.Entity<EvaluationRendement>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("Evaluation_Rendement");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.DateApparition).HasColumnName("dateApparition");
            entity.Property(e => e.DateTraitement).HasColumnName("dateTraitement");
            entity.Property(e => e.Evaluation).HasColumnName("evaluation");
            entity.Property(e => e.EvaluationTxt)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("evaluationTxt");
            entity.Property(e => e.IrmArticulation).HasColumnName("irmArticulation");
            entity.Property(e => e.Osteonecrose).HasColumnName("osteonecrose");
            entity.Property(e => e.RadioStandard).HasColumnName("radioStandard");
            entity.Property(e => e.Rendement)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("rendement");
            entity.Property(e => e.Siege)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("siege");
            entity.Property(e => e.Stade)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("stade");
            entity.Property(e => e.Symptomatique).HasColumnName("symptomatique");
            entity.Property(e => e.TraitementChirurgical).HasColumnName("traitementChirurgical");
            entity.Property(e => e.TxtIrm)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("txtIRM");
            entity.Property(e => e.TxtRadio)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("txtRadio");
            entity.Property(e => e.TxtTritement)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("txtTritement");

            entity.HasOne(d => d.Patient).WithOne(p => p.EvaluationRendement)
                .HasForeignKey<EvaluationRendement>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Evaluation_Rendement_Patient");
        });

        modelBuilder.Entity<ExamenPhysique>(entity =>
        {
            entity.HasKey(e => e.ExamenId);

            entity.ToTable("ExamenPhysique");

            entity.Property(e => e.ExamenId).HasColumnName("ExamenID");
            entity.Property(e => e.Auscultation)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.AutreAnomalies).HasColumnName("autreAnomalies");
            entity.Property(e => e.DysmorphirFaciale).HasColumnName("dysmorphirFaciale");
            entity.Property(e => e.Foie).HasColumnName("foie");
            entity.Property(e => e.FrequenceCardiaque).HasColumnName("frequenceCardiaque");
            entity.Property(e => e.FrequenceRespiration).HasColumnName("frequenceRespiration");
            entity.Property(e => e.Ictere).HasColumnName("ictere");
            entity.Property(e => e.IdVisite).HasColumnName("idVisite");
            entity.Property(e => e.PaDiastolique).HasColumnName("paDiastolique");
            entity.Property(e => e.PaSystolique).HasColumnName("paSystolique");
            entity.Property(e => e.Pc).HasColumnName("pc");
            entity.Property(e => e.Poid).HasColumnName("poid");
            entity.Property(e => e.Preciser)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("preciser");
            entity.Property(e => e.PreciserAnemalie)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("preciserAnemalie");
            entity.Property(e => e.Rate).HasColumnName("rate");
            entity.Property(e => e.Taille).HasColumnName("taille");
            entity.Property(e => e.UrinesRouges).HasColumnName("urinesRouges");

            entity.HasOne(d => d.IdVisiteNavigation).WithMany(p => p.ExamenPhysiques)
                .HasForeignKey(d => d.IdVisite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExamenPhysique_Visite");
        });

        modelBuilder.Entity<FacteursRisqueAvc>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("FacteursRisqueAVC");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Atcd).HasColumnName("ATCD");
            entity.Property(e => e.Atcdait).HasColumnName("ATCDAIT");
            entity.Property(e => e.Atcdpriapisme).HasColumnName("ATCDPriapisme");
            entity.Property(e => e.Atcdsta).HasColumnName("ATCDSTA");
            entity.Property(e => e.Avcfs).HasColumnName("AVCFS");
            entity.Property(e => e.DateAit).HasColumnName("dateAIT");
            entity.Property(e => e.DateAtcd).HasColumnName("dateATCD");
            entity.Property(e => e.DateEposodeAn).HasColumnName("dateEposodeAn");
            entity.Property(e => e.DatePriapisme).HasColumnName("datePriapisme");
            entity.Property(e => e.DateSta).HasColumnName("dateSTA");
            entity.Property(e => e.Depuis).HasColumnName("depuis");
            entity.Property(e => e.DimonutionRendement).HasColumnName("dimonutionRendement");
            entity.Property(e => e.DisparitionRapideavant1ans).HasColumnName("disparitionRapideavant1ans");
            entity.Property(e => e.EpisodeAnemie).HasColumnName("episodeAnemie");
            entity.Property(e => e.HbBase).HasColumnName("hbBase");
            entity.Property(e => e.Hbf).HasColumnName("HBF");
            entity.Property(e => e.Pnn).HasColumnName("pnn");

            entity.HasOne(d => d.Patient).WithOne(p => p.FacteursRisqueAvc)
                .HasForeignKey<FacteursRisqueAvc>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FacteursRisqueAVC_Patient");
        });

        modelBuilder.Entity<HospitalisationDepuitLaDernierVisite>(entity =>
        {
            entity.HasKey(e => e.HospitalisationId);

            entity.ToTable("HospitalisationDepuitLaDernierVisite");

            entity.Property(e => e.HospitalisationId).HasColumnName("HospitalisationID");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Diagnostic)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("diagnostic");
            entity.Property(e => e.DureeHospitalisation).HasColumnName("dureeHospitalisation");
            entity.Property(e => e.Evolution)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Hospitalisation).HasColumnName("hospitalisation");
            entity.Property(e => e.IdVisite).HasColumnName("idVisite");
            entity.Property(e => e.LieuHospitalisation)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("lieuHospitalisation");
            entity.Property(e => e.TraitementReçu)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("traitementReçu");

            entity.HasOne(d => d.IdVisiteNavigation).WithMany(p => p.HospitalisationDepuitLaDernierVisites)
                .HasForeignKey(d => d.IdVisite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HospitalisationDepuitLaDernierVisite_Visite");
        });

        modelBuilder.Entity<HospitalisationDouzeMoi>(entity =>
        {
            entity.HasKey(e => e.PatientId).HasName("PK_HospitalisationDouzeMois_1");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Diagnostique)
                .IsUnicode(false)
                .HasColumnName("diagnostique");
            entity.Property(e => e.Hospitalization).HasColumnName("hospitalization");
            entity.Property(e => e.Traitement)
                .IsUnicode(false)
                .HasColumnName("traitement");

            entity.HasOne(d => d.Patient).WithOne(p => p.HospitalisationDouzeMoi)
                .HasForeignKey<HospitalisationDouzeMoi>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HospitalisationDouzeMois_Patient");
        });

        modelBuilder.Entity<HydroxyreaSd>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("HydroxyreaSD");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AutresMedicament)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("autresMedicament");
            entity.Property(e => e.DatePneumi).HasColumnName("datePneumi");
            entity.Property(e => e.DatehaemophilusB).HasColumnName("datehaemophilusB");
            entity.Property(e => e.DatehepatitB).HasColumnName("datehepatitB");
            entity.Property(e => e.Datemeningocoque).HasColumnName("datemeningocoque");
            entity.Property(e => e.Depuis).HasColumnName("depuis");
            entity.Property(e => e.DoseHydroxyurea).HasColumnName("doseHydroxyurea");
            entity.Property(e => e.HaemophilusB).HasColumnName("haemophilusB");
            entity.Property(e => e.HepatitB).HasColumnName("hepatitB");
            entity.Property(e => e.Hydroxyurea).HasColumnName("hydroxyurea");
            entity.Property(e => e.Indication)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("indication");
            entity.Property(e => e.Meningocoque).HasColumnName("meningocoque");
            entity.Property(e => e.Penicilline).HasColumnName("penicilline");
            entity.Property(e => e.Pneumo).HasColumnName("pneumo");

            entity.HasOne(d => d.Patient).WithOne(p => p.HydroxyreaSd)
                .HasForeignKey<HydroxyreaSd>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HydroxyreaSD_Patient");
        });

        modelBuilder.Entity<Hydroxyuree>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("Hydroxyuree");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Autres)
                .IsUnicode(false)
                .HasColumnName("autres");
            entity.Property(e => e.Depuis).HasColumnName("depuis");
            entity.Property(e => e.DepuisHormonale).HasColumnName("depuisHormonale");
            entity.Property(e => e.DoseHydroxyurea).HasColumnName("doseHydroxyurea");
            entity.Property(e => e.Hydroxyurea).HasColumnName("hydroxyurea");
            entity.Property(e => e.TraitementHormonale).HasColumnName("traitementHormonale");
            entity.Property(e => e.TraitementHormonaleSpecification)
                .IsUnicode(false)
                .HasColumnName("traitementHormonaleSpecification");

            entity.HasOne(d => d.Patient).WithOne(p => p.Hydroxyuree)
                .HasForeignKey<Hydroxyuree>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_hydroxyuree_Patient");
        });

        modelBuilder.Entity<InfectionMeningite>(entity =>
        {
            entity.HasKey(e => new { e.IdInfectionMeningite, e.PatientId }).HasName("PK_infectionMeningite");

            entity.ToTable("InfectionMeningite");

            entity.Property(e => e.IdInfectionMeningite)
                .ValueGeneratedOnAdd()
                .HasColumnName("idInfectionMeningite");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.AntalgiquePallierIi).HasColumnName("antalgiquePallierII");
            entity.Property(e => e.AntalgiquePallierIii).HasColumnName("antalgiquePallierIII");
            entity.Property(e => e.AntalgiquesPalliesI).HasColumnName("antalgiquesPalliesI");
            entity.Property(e => e.Autre).HasColumnName("autre");
            entity.Property(e => e.Cephalees).HasColumnName("cephalees");
            entity.Property(e => e.Duree).HasColumnName("duree");
            entity.Property(e => e.EchangeTransfusionnel).HasColumnName("echangeTransfusionnel");
            entity.Property(e => e.Fievre).HasColumnName("fievre");
            entity.Property(e => e.GermeIsole).HasColumnName("germeIsole");
            entity.Property(e => e.HyperhydratationIv).HasColumnName("hyperhydratationIV");
            entity.Property(e => e.HyperhydratationPerso).HasColumnName("hyperhydratationPerso");
            entity.Property(e => e.LieuHospitalisation)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("lieuHospitalisation");
            entity.Property(e => e.Meningite).HasColumnName("meningite");
            entity.Property(e => e.PonctionLombaire)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ponctionLombaire");
            entity.Property(e => e.PreciserAutre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutre");
            entity.Property(e => e.PreciserSequelles)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserSequelles");
            entity.Property(e => e.Sequelles).HasColumnName("sequelles");
            entity.Property(e => e.Siege)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("siege");
            entity.Property(e => e.SiegesMeninges).HasColumnName("siegesMeninges");
            entity.Property(e => e.SignesNeurologique).HasColumnName("signesNeurologique");
            entity.Property(e => e.TransfusionSimple).HasColumnName("transfusionSimple");
            entity.Property(e => e.TypeAntibiotherapie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("typeAntibiotherapie");
            entity.Property(e => e.TypeGermeIsole)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("typeGermeIsole");

            entity.HasOne(d => d.Patient).WithMany(p => p.InfectionMeningites)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_infectionMeningite_Patient");
        });

        modelBuilder.Entity<InfectionOsteomyeliteAigue>(entity =>
        {
            entity.HasKey(e => new { e.IdInfectionOsteomyeliteAigue, e.PatientId }).HasName("PK_infectionOsteomyeliteAigue");

            entity.ToTable("InfectionOsteomyeliteAigue");

            entity.Property(e => e.IdInfectionOsteomyeliteAigue)
                .ValueGeneratedOnAdd()
                .HasColumnName("idInfectionOsteomyeliteAigue");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.AntalgiquePallierIi).HasColumnName("antalgiquePallierII");
            entity.Property(e => e.AntalgiquePallierIii).HasColumnName("antalgiquePallierIII");
            entity.Property(e => e.AntalgiquesPalliesI).HasColumnName("antalgiquesPalliesI");
            entity.Property(e => e.Autre).HasColumnName("autre");
            entity.Property(e => e.AutreSiege).HasColumnName("autreSiege");
            entity.Property(e => e.Crp).HasColumnName("CRP");
            entity.Property(e => e.DouleurExquiseLocalisee).HasColumnName("douleurExquiseLocalisee");
            entity.Property(e => e.Duree).HasColumnName("duree");
            entity.Property(e => e.EchangeTransfusionnel).HasColumnName("echangeTransfusionnel");
            entity.Property(e => e.Echographie).HasColumnName("echographie");
            entity.Property(e => e.Fievre).HasColumnName("fievre");
            entity.Property(e => e.GermeIsole).HasColumnName("germeIsole");
            entity.Property(e => e.Hemoculture).HasColumnName("hemoculture");
            entity.Property(e => e.HyperhydratationIv).HasColumnName("hyperhydratationIV");
            entity.Property(e => e.HyperhydratationPerso).HasColumnName("hyperhydratationPerso");
            entity.Property(e => e.Immobilisation).HasColumnName("immobilisation");
            entity.Property(e => e.ImpotenceFonctionnelle).HasColumnName("impotenceFonctionnelle");
            entity.Property(e => e.Irm).HasColumnName("IRM");
            entity.Property(e => e.LieuHospitalisation)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("lieuHospitalisation");
            entity.Property(e => e.OsteomyeliteAigue).HasColumnName("osteomyeliteAigue");
            entity.Property(e => e.PortEntree).HasColumnName("portEntree");
            entity.Property(e => e.PrciserAutreSiege)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("prciserAutreSiege");
            entity.Property(e => e.PreciserAutre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutre");
            entity.Property(e => e.PrelevementLocal).HasColumnName("prelevementLocal");
            entity.Property(e => e.RadiographieStandard).HasColumnName("radiographieStandard");
            entity.Property(e => e.ResultatEchographie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("resultatEchographie");
            entity.Property(e => e.ResultatIrm)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("resultatIRM");
            entity.Property(e => e.ResultatRadioStandard)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("resultatRadioStandard");
            entity.Property(e => e.SiegeOma)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("siegeOMA");
            entity.Property(e => e.TransfusionSimple).HasColumnName("transfusionSimple");
            entity.Property(e => e.TypeAntibiotherapie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("typeAntibiotherapie");
            entity.Property(e => e.TypeGermeIsole)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("typeGermeIsole");
            entity.Property(e => e.Vs).HasColumnName("VS");

            entity.HasOne(d => d.Patient).WithMany(p => p.InfectionOsteomyeliteAigues)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_infectionOsteomyeliteAigue_Patient");
        });

        modelBuilder.Entity<InfectionPulmonaire>(entity =>
        {
            entity.HasKey(e => new { e.IdInfectionPulmonaire, e.PatientId }).HasName("PK_infectionPulmonaire");

            entity.ToTable("InfectionPulmonaire");

            entity.Property(e => e.IdInfectionPulmonaire)
                .ValueGeneratedOnAdd()
                .HasColumnName("idInfectionPulmonaire");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.AntalgiquePallierIi).HasColumnName("antalgiquePallierII");
            entity.Property(e => e.AntalgiquePallierIii).HasColumnName("antalgiquePallierIII");
            entity.Property(e => e.AntalgiquesPalliesI).HasColumnName("antalgiquesPalliesI");
            entity.Property(e => e.Autre).HasColumnName("autre");
            entity.Property(e => e.Desaturation).HasColumnName("desaturation");
            entity.Property(e => e.DouleurThoraciques).HasColumnName("douleurThoraciques");
            entity.Property(e => e.Duree).HasColumnName("duree");
            entity.Property(e => e.Dyspnee).HasColumnName("dyspnee");
            entity.Property(e => e.EchangeTransfusionnel).HasColumnName("echangeTransfusionnel");
            entity.Property(e => e.Fievre).HasColumnName("fievre");
            entity.Property(e => e.FoyerRadiologique).HasColumnName("foyerRadiologique");
            entity.Property(e => e.GermeIsole).HasColumnName("germeIsole");
            entity.Property(e => e.HyperhydratationIv).HasColumnName("hyperhydratationIV");
            entity.Property(e => e.HyperhydratationPerso).HasColumnName("hyperhydratationPerso");
            entity.Property(e => e.LieuHospitalisation)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("lieuHospitalisation");
            entity.Property(e => e.PreciserAutre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutre");
            entity.Property(e => e.Siege)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("siege");
            entity.Property(e => e.TransfusionSimple).HasColumnName("transfusionSimple");
            entity.Property(e => e.TypeAntibiotherapie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("typeAntibiotherapie");
            entity.Property(e => e.TypeGermeIsole)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("typeGermeIsole");

            entity.HasOne(d => d.Patient).WithMany(p => p.InfectionPulmonaires)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_infectionPulmonaire_Patient");
        });

        modelBuilder.Entity<Irmcoeur>(entity =>
        {
            entity.HasKey(e => e.IrmcoeurId).HasName("PK_IRMcoeur_1");

            entity.ToTable("IRMcoeur");

            entity.Property(e => e.IrmcoeurId).HasColumnName("IRMcoeurID");
            entity.Property(e => e.ConcentrationMyocardique).HasColumnName("concentrationMyocardique");
            entity.Property(e => e.Cr2).HasColumnName("CR2");
            entity.Property(e => e.Ct2).HasColumnName("CT2");
            entity.Property(e => e.DateIrm)
                .HasColumnType("datetime")
                .HasColumnName("dateIRM");
            entity.Property(e => e.PatientId).HasColumnName("patientID");

            entity.HasOne(d => d.Patient).WithMany(p => p.Irmcoeurs)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IRMcoeur_Complication");
        });

        modelBuilder.Entity<Irmfoie>(entity =>
        {
            entity.HasKey(e => e.IrmfoieId).HasName("PK_IRMFoie_1");

            entity.ToTable("IRMFoie");

            entity.Property(e => e.IrmfoieId).HasColumnName("IRMfoieID");
            entity.Property(e => e.DateIrm)
                .HasColumnType("datetime")
                .HasColumnName("dateIRM");
            entity.Property(e => e.Fr2).HasColumnName("FR2");
            entity.Property(e => e.Ft2).HasColumnName("FT2");
            entity.Property(e => e.PatientId).HasColumnName("patientID");

            entity.HasOne(d => d.Patient).WithMany(p => p.Irmfoies)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IRMFoie_ComplicationFoie");
        });

        modelBuilder.Entity<NiveauEducation>(entity =>
        {
            entity.ToTable("NiveauEducation");

            entity.Property(e => e.NiveauEducationId).HasColumnName("Niveau_Education_ID");
            entity.Property(e => e.NiveauEducationDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Niveau_Education_Description");
        });

        modelBuilder.Entity<OrdonnancedeSortie>(entity =>
        {
            entity.HasKey(e => e.IdOrdonnance);

            entity.ToTable("OrdonnancedeSortie");

            entity.Property(e => e.IdOrdonnance).HasColumnName("idOrdonnance");
            entity.Property(e => e.AutreRemarque)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("autreRemarque");
            entity.Property(e => e.DoseParPrise).HasColumnName("doseParPrise");
            entity.Property(e => e.Duree).HasColumnName("duree");
            entity.Property(e => e.IdVisite).HasColumnName("idVisite");
            entity.Property(e => e.NomMeducament)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nomMeducament");
            entity.Property(e => e.RythmeJoursSemaine).HasColumnName("rythmeJoursSemaine");
            entity.Property(e => e.VoieAdministration).HasColumnName("voieAdministration");

            entity.HasOne(d => d.IdVisiteNavigation).WithMany(p => p.OrdonnancedeSorties)
                .HasForeignKey(d => d.IdVisite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrdonnancedeSortie_Visite");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.ToTable("Patient");

            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.ActivieProfessionnelle).HasColumnName("activieProfessionnelle");
            entity.Property(e => e.Addresse)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("addresse");
            entity.Property(e => e.Archive).HasColumnName("archive");
            entity.Property(e => e.Autre).HasColumnName("autre");
            entity.Property(e => e.Cnam).HasColumnName("CNAM");
            entity.Property(e => e.ConsanguiniteParents).HasColumnName("consanguiniteParents");
            entity.Property(e => e.DateInclusion)
                .HasColumnType("datetime")
                .HasColumnName("dateInclusion");
            entity.Property(e => e.DateNaissance)
                .HasColumnType("datetime")
                .HasColumnName("dateNaissance");
            entity.Property(e => e.Frere).HasColumnName("frere");
            entity.Property(e => e.HemoglobinopathieFamiliale).HasColumnName("hemoglobinopathieFamiliale");
            entity.Property(e => e.Hospitalisation).HasColumnName("hospitalisation");
            entity.Property(e => e.InclusionPar).HasColumnName("inclusionPar");
            entity.Property(e => e.MaladieId).HasColumnName("maladieID");
            entity.Property(e => e.Mere).HasColumnName("mere");
            entity.Property(e => e.NbrHospitalisation).HasColumnName("nbrHospitalisation");
            entity.Property(e => e.NbrSiblings).HasColumnName("nbrSiblings");
            entity.Property(e => e.NbrSiblingsAvecMaladie).HasColumnName("nbrSiblingsAvecMaladie");
            entity.Property(e => e.NiveauEducationId).HasColumnName("niveauEducationID");
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom");
            entity.Property(e => e.NotionConseilGenetiquePourParents).HasColumnName("notionConseilGenetiquePourParents");
            entity.Property(e => e.NumTelephone)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("numTelephone");
            entity.Property(e => e.NumeroDossier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("numeroDossier");
            entity.Property(e => e.Pere).HasColumnName("pere");
            entity.Property(e => e.Prenom)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("prenom");
            entity.Property(e => e.RaisonArchive)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("raisonArchive");
            entity.Property(e => e.RecycleBin).HasColumnName("recycleBin");
            entity.Property(e => e.Residence)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("residence");
            entity.Property(e => e.Sexe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sexe");
            entity.Property(e => e.Soeur).HasColumnName("soeur");
            entity.Property(e => e.SpecificationConsanguiniteParents)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("specificationConsanguiniteParents");

            entity.HasOne(d => d.Maladie).WithMany(p => p.Patients)
                .HasForeignKey(d => d.MaladieId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Patient_TypeMaladie");

            entity.HasOne(d => d.NiveauEducation).WithMany(p => p.Patients)
                .HasForeignKey(d => d.NiveauEducationId)
                .HasConstraintName("FK_Patient_NiveauEducation");

            entity.HasMany(d => d.Chelateurs).WithMany(p => p.Patients)
                .UsingEntity<Dictionary<string, object>>(
                    "ChelateurPatient",
                    r => r.HasOne<Chelateur>().WithMany()
                        .HasForeignKey("ChelateurId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ChelateurPatient_Chelateur"),
                    l => l.HasOne<Patient>().WithMany()
                        .HasForeignKey("PatientId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ChelateurPatient_Patient"),
                    j =>
                    {
                        j.HasKey("PatientId", "ChelateurId").HasName("PK_ChelateurPatient_1");
                        j.ToTable("ChelateurPatient");
                        j.IndexerProperty<int>("PatientId").HasColumnName("patientID");
                        j.IndexerProperty<short>("ChelateurId").HasColumnName("chelateurID");
                    });
        });

        modelBuilder.Entity<PerscriptionMedicale>(entity =>
        {
            entity.HasKey(e => e.PerscriptionId);

            entity.ToTable("PerscriptionMedicale");

            entity.Property(e => e.PerscriptionId).HasColumnName("perscriptionID");
            entity.Property(e => e.AutreBilan)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("autreBilan");
            entity.Property(e => e.AutrePrescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("autrePrescription");
            entity.Property(e => e.AutretypeProduitSanguin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("autretypeProduitSanguin");
            entity.Property(e => e.BilanVisite)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("bilanVisite");
            entity.Property(e => e.Durree).HasColumnName("durree");
            entity.Property(e => e.IdVisite).HasColumnName("idVisite");
            entity.Property(e => e.QualitéSangFiltre).HasColumnName("qualitéSangFiltre");
            entity.Property(e => e.QualitéSangIrradie).HasColumnName("qualitéSangIrradie");
            entity.Property(e => e.QualitéSangLave).HasColumnName("qualitéSangLave");
            entity.Property(e => e.Quantité).HasColumnName("quantité");
            entity.Property(e => e.TypeProduitSanguin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("typeProduitSanguin");

            entity.HasOne(d => d.IdVisiteNavigation).WithMany(p => p.PerscriptionMedicales)
                .HasForeignKey(d => d.IdVisite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PerscriptionMedicale_Visite");
        });

        modelBuilder.Entity<PlaintesFonctionnelle>(entity =>
        {
            entity.HasKey(e => e.PlaintesId);

            entity.Property(e => e.PlaintesId).HasColumnName("plaintesID");
            entity.Property(e => e.EvolutionActuelle)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("evolutionActuelle");
            entity.Property(e => e.IdVisite).HasColumnName("idVisite");
            entity.Property(e => e.PlaintesFonctionnelle1).HasColumnName("plaintesFonctionnelle");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("type");

            entity.HasOne(d => d.IdVisiteNavigation).WithMany(p => p.PlaintesFonctionnelles)
                .HasForeignKey(d => d.IdVisite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaintesFonctionnelles_Visite");
        });

        modelBuilder.Entity<Priapisme>(entity =>
        {
            entity.HasKey(e => new { e.IdPriapisme, e.PatientId });

            entity.ToTable("Priapisme");

            entity.Property(e => e.IdPriapisme)
                .ValueGeneratedOnAdd()
                .HasColumnName("idPriapisme");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.AntalgiquePallierIi).HasColumnName("antalgiquePallierII");
            entity.Property(e => e.AntalgiquePallierIii).HasColumnName("antalgiquePallierIII");
            entity.Property(e => e.AntalgiquesPalliesI).HasColumnName("antalgiquesPalliesI");
            entity.Property(e => e.Autre).HasColumnName("autre");
            entity.Property(e => e.DelaiTraitementChirurgical).HasColumnName("delaiTraitementChirurgical");
            entity.Property(e => e.DelaiTraitementMedical).HasColumnName("delaiTraitementMedical");
            entity.Property(e => e.DureeEpisode).HasColumnName("dureeEpisode");
            entity.Property(e => e.DureePriapisme).HasColumnName("dureePriapisme");
            entity.Property(e => e.EchangeTransfusionnel).HasColumnName("echangeTransfusionnel");
            entity.Property(e => e.ErectionDoulouruse).HasColumnName("erectionDoulouruse");
            entity.Property(e => e.ErectionNonDouloureuse).HasColumnName("erectionNonDouloureuse");
            entity.Property(e => e.HeureSurvenue).HasColumnName("heureSurvenue");
            entity.Property(e => e.Hospitalisation).HasColumnName("hospitalisation");
            entity.Property(e => e.HyperhydratationIv).HasColumnName("hyperhydratationIV");
            entity.Property(e => e.HyperhydratationPerso).HasColumnName("hyperhydratationPerso");
            entity.Property(e => e.LieuHospitalisation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("lieuHospitalisation");
            entity.Property(e => e.PreciserAutre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutre");
            entity.Property(e => e.Priapisme1).HasColumnName("priapisme");
            entity.Property(e => e.ResolutionSpontanee).HasColumnName("resolutionSpontanee");
            entity.Property(e => e.TraitementChirurgical).HasColumnName("traitementChirurgical");
            entity.Property(e => e.TraitementMedicalSpecifique).HasColumnName("traitementMedicalSpecifique");
            entity.Property(e => e.TransfusionSimple).HasColumnName("transfusionSimple");
            entity.Property(e => e.TypeTraitementChirurgical)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("typeTraitementChirurgical");
            entity.Property(e => e.TypeTraitementMedical)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("typeTraitementMedical");

            entity.HasOne(d => d.Patient).WithMany(p => p.Priapismes)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Priapisme_Patient");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Role");

            entity.Property(e => e.RoleId).HasColumnName("roleID");
            entity.Property(e => e.RoleDescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("roleDescription");
        });

        modelBuilder.Entity<SdchelationActuelle>(entity =>
        {
            entity.HasKey(e => new { e.PatientId, e.ChelateurId }).HasName("PK_ChelationActuelleSD");

            entity.ToTable("SDChelationActuelle");

            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.ChelateurId).HasColumnName("chelateurID");
            entity.Property(e => e.Posologie).HasColumnName("posologie");
            entity.Property(e => e.Voie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("voie");

            entity.HasOne(d => d.Chelateur).WithMany(p => p.SdchelationActuelles)
                .HasForeignKey(d => d.ChelateurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SDChelationActuelle_Chelateur");

            entity.HasOne(d => d.Patient).WithMany(p => p.SdchelationActuelles)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SDChelationActuelle_SyndromeDrepanocytairePatient");
        });

        modelBuilder.Entity<Sddiagnostic>(entity =>
        {
            entity.HasKey(e => e.PatientId).HasName("PK_DiagnosticSD");

            entity.ToTable("SDDiagnostic");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Anemie).HasColumnName("anemie");
            entity.Property(e => e.AutreComplication).HasColumnName("autreComplication");
            entity.Property(e => e.AutreHb)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("autreHB");
            entity.Property(e => e.ComplicationAigue).HasColumnName("complicationAigue");
            entity.Property(e => e.ElectrophoreseAvantPremiereTransfusion).HasColumnName("electrophoreseAvantPremiereTransfusion");
            entity.Property(e => e.Ferritine).HasColumnName("ferritine");
            entity.Property(e => e.Hemoglobine).HasColumnName("hemoglobine");
            entity.Property(e => e.Ictere).HasColumnName("ictere");
            entity.Property(e => e.NbrGlobulesBlancs).HasColumnName("nbrGlobulesBlancs");
            entity.Property(e => e.Poids).HasColumnName("poids");
            entity.Property(e => e.Reticulocyte).HasColumnName("reticulocyte");
            entity.Property(e => e.SpecificationAutre)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("specificationAutre");
            entity.Property(e => e.SpecificationCa)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("specificationCA");
            entity.Property(e => e.SpecificationEf)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("specificationEF");
            entity.Property(e => e.Splenomegalie).HasColumnName("splenomegalie");
            entity.Property(e => e.SplenomegalieCourant).HasColumnName("splenomegalieCourant");
            entity.Property(e => e.Taille).HasColumnName("taille");
            entity.Property(e => e.TauxPlaquette).HasColumnName("tauxPlaquette");

            entity.HasOne(d => d.Patient).WithOne(p => p.Sddiagnostic)
                .HasForeignKey<Sddiagnostic>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SDDiagnostic_SyndromeDrepanocytairePatient");
        });

        modelBuilder.Entity<Sdtransfusion>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("SDTransfusion");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AgePremiereTransfusion).HasColumnName("agePremiereTransfusion");
            entity.Property(e => e.AvgVolumeTransfusion12mois).HasColumnName("avgVolumeTransfusion12mois");
            entity.Property(e => e.Cg).HasColumnName("CG");
            entity.Property(e => e.DateArretesEtp).HasColumnName("dateArretesETP");
            entity.Property(e => e.DateArretesTransfusionSimple).HasColumnName("dateArretesTransfusionSimple");
            entity.Property(e => e.DateDebut).HasColumnName("dateDebut");
            entity.Property(e => e.DateDebutTransfusionSimple).HasColumnName("dateDebutTransfusionSimple");
            entity.Property(e => e.DernierRai)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("dernierRAI");
            entity.Property(e => e.EtpreguliereArretes).HasColumnName("ETPReguliereArretes");
            entity.Property(e => e.Indication)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("indication");
            entity.Property(e => e.IndicationEchangeTransfusionOccasionnele)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("indicationEchangeTransfusionOccasionnele");
            entity.Property(e => e.IndicationTransfusionOccasionnele)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("indicationTransfusionOccasionnele");
            entity.Property(e => e.IndicationTransfusionReguliereSimple)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("indicationTransfusionReguliereSimple");
            entity.Property(e => e.NbrTransfusion12mois).HasColumnName("nbrTransfusion12mois");
            entity.Property(e => e.ReactionTransfusion).HasColumnName("reactionTransfusion");
            entity.Property(e => e.SpecificationDernierRai)
                .IsUnicode(false)
                .HasColumnName("specificationDernierRai");
            entity.Property(e => e.SpecificationReactionTransfusion)
                .IsUnicode(false)
                .HasColumnName("specificationReactionTransfusion");
            entity.Property(e => e.Transfusion12mois).HasColumnName("transfusion12mois");
            entity.Property(e => e.TransfusionOccasionnelle).HasColumnName("transfusionOccasionnelle");
            entity.Property(e => e.TransfusionReguliereArretes).HasColumnName("transfusionReguliereArretes");
            entity.Property(e => e.TransfusionReguliereSimple).HasColumnName("transfusionReguliereSimple");
            entity.Property(e => e.VoieTransfusion).IsUnicode(false);

            entity.HasOne(d => d.Patient).WithOne(p => p.Sdtransfusion)
                .HasForeignKey<Sdtransfusion>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SDTransfusion_SyndromeDrepanocytairePatient");
        });

        modelBuilder.Entity<SdtransfusionActuelle>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("SDTransfusionActuelle");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.DateDerniere).HasColumnName("dateDerniere");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("type");
            entity.Property(e => e.Volume).HasColumnName("volume");

            entity.HasOne(d => d.Patient).WithOne(p => p.SdtransfusionActuelle)
                .HasForeignKey<SdtransfusionActuelle>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SDTransfusionActuelle_SyndromeDrepanocytairePatient");
        });

        modelBuilder.Entity<Splenectomie>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("Splenectomie");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Specifier)
                .IsUnicode(false)
                .HasColumnName("specifier");
            entity.Property(e => e.Splenectomie1).HasColumnName("Splenectomie");

            entity.HasOne(d => d.Patient).WithOne(p => p.Splenectomie)
                .HasForeignKey<Splenectomie>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Splenectomie_Patient");
        });

        modelBuilder.Entity<StchelationActuelle>(entity =>
        {
            entity.HasKey(e => new { e.PatientId, e.ChelateurId }).HasName("PK_ChelationActuelle_1");

            entity.ToTable("STChelationActuelle");

            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.ChelateurId).HasColumnName("chelateurID");
            entity.Property(e => e.Posologie).HasColumnName("posologie");
            entity.Property(e => e.Voie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("voie");

            entity.HasOne(d => d.Chelateur).WithMany(p => p.StchelationActuelles)
                .HasForeignKey(d => d.ChelateurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChelationActuelle_Chelateur");

            entity.HasOne(d => d.Patient).WithMany(p => p.StchelationActuelles)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChelationActuelle_SyndromeThalassemiquePatient");
        });

        modelBuilder.Entity<Stdiagnostic>(entity =>
        {
            entity.HasKey(e => e.PatientId).HasName("PK_Diagnostic");

            entity.ToTable("STDiagnostic");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Anemie).HasColumnName("anemie");
            entity.Property(e => e.AnomaliesSquelettiques).HasColumnName("anomaliesSquelettiques");
            entity.Property(e => e.AutresCirconstances).HasColumnName("autresCirconstances");
            entity.Property(e => e.DysmorphieFaciale).HasColumnName("dysmorphieFaciale");
            entity.Property(e => e.ElectrophoreseAvantPremiereTransfusion).HasColumnName("electrophoreseAvantPremiereTransfusion");
            entity.Property(e => e.Ferritine).HasColumnName("ferritine");
            entity.Property(e => e.Hemoglobine).HasColumnName("hemoglobine");
            entity.Property(e => e.Hepatomegalie).HasColumnName("hepatomegalie");
            entity.Property(e => e.Jaundice).HasColumnName("jaundice");
            entity.Property(e => e.NbrGlobulesBlancs).HasColumnName("nbrGlobulesBlancs");
            entity.Property(e => e.Poids).HasColumnName("poids");
            entity.Property(e => e.Specification)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("specification");
            entity.Property(e => e.Splenomegalie).HasColumnName("splenomegalie");
            entity.Property(e => e.SplenomegalieCourant).HasColumnName("splenomegalieCourant");
            entity.Property(e => e.Taille).HasColumnName("taille");
            entity.Property(e => e.TauxPlaquette).HasColumnName("tauxPlaquette");

            entity.HasOne(d => d.Patient).WithOne(p => p.Stdiagnostic)
                .HasForeignKey<Stdiagnostic>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_STDiagnostic_SyndromeThalassemiquePatient");
        });

        modelBuilder.Entity<SttransfusionActuelle>(entity =>
        {
            entity.HasKey(e => e.PatientId).HasName("PK_TransfusionActuelle");

            entity.ToTable("STTransfusionActuelle");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.DateDerniere).HasColumnName("dateDerniere");
            entity.Property(e => e.Volume).HasColumnName("volume");

            entity.HasOne(d => d.Patient).WithOne(p => p.SttransfusionActuelle)
                .HasForeignKey<SttransfusionActuelle>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransfusionActuelle_SyndromeThalassemiquePatient");
        });

        modelBuilder.Entity<SyndromeDrepanocytairePatient>(entity =>
        {
            entity.HasKey(e => e.PatienId);

            entity.ToTable("SyndromeDrepanocytairePatient");

            entity.Property(e => e.PatienId)
                .ValueGeneratedNever()
                .HasColumnName("patienID");
            entity.Property(e => e.Preciser)
                .IsUnicode(false)
                .HasColumnName("preciser");
            entity.Property(e => e.SBeta)
                .IsUnicode(false)
                .HasColumnName("sBeta");
            entity.Property(e => e.SdTypeMaladie)
                .IsUnicode(false)
                .HasColumnName("sdTypeMaladie");

            entity.HasOne(d => d.Patien).WithOne(p => p.SyndromeDrepanocytairePatient)
                .HasForeignKey<SyndromeDrepanocytairePatient>(d => d.PatienId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SyndromeDrepanocytairePatient_Patient");
        });

        modelBuilder.Entity<SyndromeThalassemiquePatient>(entity =>
        {
            entity.HasKey(e => e.PatienId);

            entity.ToTable("SyndromeThalassemiquePatient");

            entity.Property(e => e.PatienId)
                .ValueGeneratedNever()
                .HasColumnName("patienID");
            entity.Property(e => e.BetaThalassemieDependante).HasColumnName("betaThalassemieDependante");
            entity.Property(e => e.BetaZeroThalassemie).HasColumnName("betaZeroThalassemie");
            entity.Property(e => e.Mutation)
                .IsUnicode(false)
                .HasColumnName("mutation");

            entity.HasOne(d => d.Patien).WithOne(p => p.SyndromeThalassemiquePatient)
                .HasForeignKey<SyndromeThalassemiquePatient>(d => d.PatienId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SyndromeThalassemiquePatient_Patient");
        });

        modelBuilder.Entity<TherapieTransfusionnelle>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("TherapieTransfusionnelle");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.AverageVolumeTranfusion).HasColumnName("averageVolumeTranfusion");
            entity.Property(e => e.CrRedScells).HasColumnName("crRedSCells");
            entity.Property(e => e.DateArretesEtp).HasColumnName("dateArretesETP");
            entity.Property(e => e.DateArretesTransSimple).HasColumnName("dateArretesTransSimple");
            entity.Property(e => e.DateDebEchangeTranssimple).HasColumnName("dateDebEchangeTranssimple");
            entity.Property(e => e.DateDebTranssimple).HasColumnName("dateDebTranssimple");
            entity.Property(e => e.DernierRai)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("dernierRAI");
            entity.Property(e => e.EchangeTransfusionOccasionnelle).HasColumnName("echangeTransfusionOccasionnelle");
            entity.Property(e => e.EchangeTransfusionReguliers).HasColumnName("echangeTransfusionReguliers");
            entity.Property(e => e.EtpregulieresArretes).HasColumnName("ETPRegulieresArretes");
            entity.Property(e => e.IndicationEchangeTransfusionOcca)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("indicationEchangeTransfusionOcca");
            entity.Property(e => e.IndicationEchangeTransfusionReg)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("indicationEchangeTransfusionReg");
            entity.Property(e => e.IndicationTransfusionOcca)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("indicationTransfusionOcca");
            entity.Property(e => e.IndicationTransfusionReg)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("indicationTransfusionReg");
            entity.Property(e => e.NbreTransfusion).HasColumnName("nbreTransfusion");
            entity.Property(e => e.PreciserAutre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutre");
            entity.Property(e => e.Sang12moisAvantInclusion).HasColumnName("sang12moisAvantInclusion");
            entity.Property(e => e.SpecifiertransfusionReaction)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TotalNumbreTransfusion).HasColumnName("totalNumbreTransfusion");
            entity.Property(e => e.Transfusion).HasColumnName("transfusion");
            entity.Property(e => e.TransfusionOccasionnelle).HasColumnName("transfusionOccasionnelle");
            entity.Property(e => e.TransfusionReaction).HasColumnName("transfusionReaction");
            entity.Property(e => e.TransfusionReguliereArretes).HasColumnName("transfusionReguliereArretes");
            entity.Property(e => e.TransfusionReguliereSimple).HasColumnName("transfusionReguliereSimple");
            entity.Property(e => e.TypeTransfusion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("typeTransfusion");
            entity.Property(e => e.VoieTransfusion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("voieTransfusion");

            entity.HasOne(d => d.Patient).WithOne(p => p.TherapieTransfusionnelle)
                .HasForeignKey<TherapieTransfusionnelle>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TherapieTransfusionnelle_SyndromeDrepanocytairePatient");
        });

        modelBuilder.Entity<ThromboseArtereCentralRetine>(entity =>
        {
            entity.HasKey(e => new { e.IdThromboseArtereCentralRetine, e.PatientId });

            entity.ToTable("ThromboseArtereCentralRetine");

            entity.Property(e => e.IdThromboseArtereCentralRetine)
                .ValueGeneratedOnAdd()
                .HasColumnName("idThromboseArtereCentralRetine");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.AntalgiquePallierIi).HasColumnName("antalgiquePallierII");
            entity.Property(e => e.AntalgiquePallierIii).HasColumnName("antalgiquePallierIII");
            entity.Property(e => e.AntalgiquesPalliesI).HasColumnName("antalgiquesPalliesI");
            entity.Property(e => e.Autre).HasColumnName("autre");
            entity.Property(e => e.AutreTraitement).HasColumnName("autreTraitement");
            entity.Property(e => e.CeciteBrutale).HasColumnName("ceciteBrutale");
            entity.Property(e => e.EchangeTransfusionnel).HasColumnName("echangeTransfusionnel");
            entity.Property(e => e.Fievre).HasColumnName("fievre");
            entity.Property(e => e.FlouVisuel).HasColumnName("flouVisuel");
            entity.Property(e => e.FondOeil).HasColumnName("fondOeil");
            entity.Property(e => e.Hospitalisation).HasColumnName("hospitalisation");
            entity.Property(e => e.HyperhydratationIv).HasColumnName("hyperhydratationIV");
            entity.Property(e => e.HyperhydratationPerso).HasColumnName("hyperhydratationPerso");
            entity.Property(e => e.LieuHospitalisation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("lieuHospitalisation");
            entity.Property(e => e.PreciserAutre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutre");
            entity.Property(e => e.Priapisme).HasColumnName("priapisme");
            entity.Property(e => e.Resultat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("resultat");
            entity.Property(e => e.Scotome).HasColumnName("scotome");
            entity.Property(e => e.TransfusionSimple).HasColumnName("transfusionSimple");

            entity.HasOne(d => d.Patient).WithMany(p => p.ThromboseArtereCentralRetines)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ThromboseArtereCentralRetine_Patient");
        });

        modelBuilder.Entity<ThromboseRenale>(entity =>
        {
            entity.HasKey(e => new { e.IdThromboseRetine, e.PatientId });

            entity.ToTable("ThromboseRenale");

            entity.Property(e => e.IdThromboseRetine)
                .ValueGeneratedOnAdd()
                .HasColumnName("idThromboseRetine");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.AntalgiquePallierIi).HasColumnName("antalgiquePallierII");
            entity.Property(e => e.AntalgiquePallierIii).HasColumnName("antalgiquePallierIII");
            entity.Property(e => e.AntalgiquesPalliesI).HasColumnName("antalgiquesPalliesI");
            entity.Property(e => e.Autre).HasColumnName("autre");
            entity.Property(e => e.Ceatinemie).HasColumnName("ceatinemie");
            entity.Property(e => e.DouleursAbdominales).HasColumnName("douleursAbdominales");
            entity.Property(e => e.DouleursLombaires).HasColumnName("douleursLombaires");
            entity.Property(e => e.EchangeTransfusionnel).HasColumnName("echangeTransfusionnel");
            entity.Property(e => e.EchodopplerRenale).HasColumnName("echodopplerRenale");
            entity.Property(e => e.EpurationExtraRentale).HasColumnName("epurationExtraRentale");
            entity.Property(e => e.GrosRein).HasColumnName("grosRein");
            entity.Property(e => e.HematurieMacroscopique).HasColumnName("hematurieMacroscopique");
            entity.Property(e => e.HematurieMicroscopique).HasColumnName("hematurieMicroscopique");
            entity.Property(e => e.Hospitalisation).HasColumnName("hospitalisation");
            entity.Property(e => e.Hta).HasColumnName("HTA");
            entity.Property(e => e.HyperhydratationIv).HasColumnName("hyperhydratationIV");
            entity.Property(e => e.HyperhydratationPerso).HasColumnName("hyperhydratationPerso");
            entity.Property(e => e.InsuffisanceRenale).HasColumnName("insuffisanceRenale");
            entity.Property(e => e.Lieu)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("lieu");
            entity.Property(e => e.OligoAnurie).HasColumnName("oligoAnurie");
            entity.Property(e => e.Preciser)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciser");
            entity.Property(e => e.PreciserAutre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("preciserAutre");
            entity.Property(e => e.ThromboseRenale1).HasColumnName("thromboseRenale");
            entity.Property(e => e.TransfusionSimple).HasColumnName("transfusionSimple");
            entity.Property(e => e.Uree).HasColumnName("uree");

            entity.HasOne(d => d.Patient).WithMany(p => p.ThromboseRenales)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ThromboseRenale_Patient");
        });

        modelBuilder.Entity<TraitementChelateurReçu>(entity =>
        {
            entity.HasKey(e => new { e.VisiteId, e.ChelateurId }).HasName("PK_TraitementChelateurReçu_1");

            entity.ToTable("TraitementChelateurReçu");

            entity.Property(e => e.VisiteId).HasColumnName("visiteID");
            entity.Property(e => e.ChelateurId).HasColumnName("chelateurID");
            entity.Property(e => e.Depuis).HasColumnName("depuis");
            entity.Property(e => e.Observance)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("observance");
            entity.Property(e => e.Posologie).HasColumnName("posologie");
            entity.Property(e => e.Voie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("voie");

            entity.HasOne(d => d.Chelateur).WithMany(p => p.TraitementChelateurReçus)
                .HasForeignKey(d => d.ChelateurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TraitementChelateurReçu_Chelateur");

            entity.HasOne(d => d.Visite).WithMany(p => p.TraitementChelateurReçus)
                .HasForeignKey(d => d.VisiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TraitementChelateurReçu_Visite");
        });

        modelBuilder.Entity<Transfusion>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("Transfusion");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.AgePremiereTransfusion).HasColumnName("agePremiereTransfusion");
            entity.Property(e => e.AvgVolumeTransfusion12mois).HasColumnName("avgVolumeTransfusion12mois");
            entity.Property(e => e.Cg).HasColumnName("CG");
            entity.Property(e => e.DernierRai)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("dernierRAI");
            entity.Property(e => e.NbrTansfusionTotal).HasColumnName("nbrTansfusionTotal");
            entity.Property(e => e.NbrTransfusion12mois).HasColumnName("nbrTransfusion12mois");
            entity.Property(e => e.ReactionTransfusion).HasColumnName("reactionTransfusion");
            entity.Property(e => e.SpecificationDernierRai)
                .IsUnicode(false)
                .HasColumnName("specificationDernierRai");
            entity.Property(e => e.SpecificationReactionTransfusion)
                .IsUnicode(false)
                .HasColumnName("specificationReactionTransfusion");
            entity.Property(e => e.Transfusion12mois).HasColumnName("transfusion12mois");

            entity.HasOne(d => d.Patient).WithOne(p => p.Transfusion)
                .HasForeignKey<Transfusion>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transfusion_SyndromeThalassemiquePatient");
        });

        modelBuilder.Entity<TransplantationMoelleOsseuse>(entity =>
        {
            entity.HasKey(e => e.PatientId);

            entity.ToTable("TransplantationMoelleOsseuse");

            entity.Property(e => e.PatientId)
                .ValueGeneratedNever()
                .HasColumnName("patientID");
            entity.Property(e => e.DonneurIntraFamilialeHla).HasColumnName("donneurIntraFamilialeHLA");
            entity.Property(e => e.Gmo).HasColumnName("GMO");
            entity.Property(e => e.Gmodate)
                .HasColumnType("datetime")
                .HasColumnName("GMODate");
            entity.Property(e => e.GuerisonApresGmo).HasColumnName("guerisonApresGMO");
            entity.Property(e => e.MembreFamilleNonTeste).HasColumnName("membreFamilleNonTeste");
            entity.Property(e => e.MembreFamilleNonTesteSpecification)
                .IsUnicode(false)
                .HasColumnName("membreFamilleNonTesteSpecification");
            entity.Property(e => e.TypageHla).HasColumnName("typageHLA");
            entity.Property(e => e.TypageHladate)
                .HasColumnType("datetime")
                .HasColumnName("typageHLADate");

            entity.HasOne(d => d.Patient).WithOne(p => p.TransplantationMoelleOsseuse)
                .HasForeignKey<TransplantationMoelleOsseuse>(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransplantationMoelleOsseuse_Patient");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.UserId).HasColumnName("userID");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.ActiveUntil)
                .HasColumnType("datetime")
                .HasColumnName("activeUntil");
            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasColumnName("dateCreation");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Mobile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("mobile");
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Prenom)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("prenom");
            entity.Property(e => e.RecycleBin).HasColumnName("recycleBin");
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("userName");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_User_Role");
        });

        modelBuilder.Entity<Visite>(entity =>
        {
            entity.ToTable("Visite");

            entity.Property(e => e.VisiteId).HasColumnName("visiteID");
            entity.Property(e => e.DateVisite)
                .HasColumnType("datetime")
                .HasColumnName("dateVisite");
            entity.Property(e => e.NbVisite).HasColumnName("nbVisite");
            entity.Property(e => e.PatientId).HasColumnName("patientID");
            entity.Property(e => e.UserId).HasColumnName("userID");

            entity.HasOne(d => d.Patient).WithMany(p => p.Visites)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Visite_patient");

            entity.HasOne(d => d.User).WithMany(p => p.Visites)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Visite_User");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
