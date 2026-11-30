using DevisObseques.Api.Services;

namespace DevisObseques.Api.Tests;

public class CalculateurDevisTests
{
    private readonly CalculateurDevis _calculateur = new();

    [Fact]
    public void Calculer_DevisSansLigne_RenvoieDesTotauxAZero()
    {
        var devis = Fabrique.Devis();

        var totaux = _calculateur.Calculer(devis);

        Assert.Equal(0m, totaux.TotalBrutHT);
        Assert.Equal(0m, totaux.TotalTTC);
        Assert.Empty(totaux.Tva);
    }

    [Fact]
    public void Calculer_UneLigneSansRemise_MultiplieLaQuantiteParLePrixUnitaire()
    {
        var devis = Fabrique.Devis(lignes: Fabrique.Ligne(prixUnitaireHT: 78.00m, quantite: 4));

        var totaux = _calculateur.Calculer(devis);

        Assert.Equal(312.00m, totaux.TotalBrutHT);
        Assert.Equal(0m, totaux.TotalRemise);
        Assert.Equal(312.00m, totaux.TotalNetHT);
    }

    [Fact]
    public void Calculer_LigneAVingtPourCent_AjouteLaTvaAuTotalTTC()
    {
        var devis = Fabrique.Devis(lignes: Fabrique.Ligne(prixUnitaireHT: 480.00m));

        var totaux = _calculateur.Calculer(devis);

        Assert.Equal(96.00m, totaux.TotalTva);
        Assert.Equal(576.00m, totaux.TotalTTC);
    }
}
