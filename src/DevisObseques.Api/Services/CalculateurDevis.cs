using DevisObseques.Api.Domaine;

namespace DevisObseques.Api.Services;

/// <summary>
/// Calcule les totaux d'un devis. Les règles sont décrites dans docs/regles-metier.md.
/// </summary>
public sealed class CalculateurDevis
{
    public const int RemiseMaximalePourcentage = 15;
    public const int DureeValiditeJours = 30;

    public TotauxDevis Calculer(Devis devis)
    {
        var tauxRemise = devis.RemisePourcentage / 100m;

        decimal totalBrutHT = 0m;
        decimal totalRemise = 0m;
        var basesParTaux = new SortedDictionary<decimal, decimal>();

        foreach (var ligne in devis.Lignes)
        {
            var montantBrut = ligne.Quantite * ligne.PrixUnitaireHT;
            var remise = Arrondir(montantBrut * tauxRemise);
            var montantNet = montantBrut - remise;

            totalBrutHT += montantBrut;
            totalRemise += remise;

            basesParTaux[ligne.TauxTva] = basesParTaux.GetValueOrDefault(ligne.TauxTva) + montantNet;
        }

        var tva = basesParTaux
            .Select(parTaux => new LigneTva(
                Taux: parTaux.Key,
                BaseHT: parTaux.Value,
                Montant: Math.Round(parTaux.Value * parTaux.Key / 100m, 2)))
            .ToList();

        var totalNetHT = totalBrutHT - totalRemise;
        var totalTva = tva.Sum(ligne => ligne.Montant);

        return new TotauxDevis(totalBrutHT, totalRemise, totalNetHT, tva, totalTva, totalNetHT + totalTva);
    }

    public static DateOnly CalculerDateValidite(DateOnly dateCreation) => dateCreation.AddDays(DureeValiditeJours);

    public bool EstExpire(Devis devis, DateOnly aujourdhui) => aujourdhui >= devis.DateValidite;

    private static decimal Arrondir(decimal montant) => Math.Round(montant, 2, MidpointRounding.AwayFromZero);
}
