using DevisObseques.Api.Domaine;

namespace DevisObseques.Api.Tests;

/// <summary>Construit des objets de test avec des valeurs par défaut fictives.</summary>
internal static class Fabrique
{
    public static readonly DateOnly DateCreationParDefaut = new(2026, 3, 2);

    public static Devis Devis(int remisePourcentage = 0, StatutDevis statut = StatutDevis.Brouillon, params LigneDevis[] lignes)
    {
        var devis = new Devis
        {
            Id = 1,
            Numero = "DEV-2026-0001",
            DateCreation = DateCreationParDefaut,
            DateValidite = DateCreationParDefaut.AddDays(30),
            Statut = statut,
            Contact = new Contact("Durand-Test", "Camille", "camille.durand@exemple.test", "01 00 00 00 00"),
            Defunt = new Defunt("Durand-Test", "Marcel", new DateOnly(1940, 5, 17), new DateOnly(2026, 3, 1)),
            RemisePourcentage = remisePourcentage,
        };

        devis.Lignes.AddRange(lignes);
        return devis;
    }

    public static LigneDevis Ligne(decimal prixUnitaireHT, int quantite = 1, decimal tauxTva = 20m, bool remisable = true) => new()
    {
        Id = 1,
        CodePrestation = "TEST",
        Libelle = "Prestation de test",
        Categorie = CategoriePrestation.Ceremonie,
        Quantite = quantite,
        PrixUnitaireHT = prixUnitaireHT,
        TauxTva = tauxTva,
        Remisable = remisable,
    };
}
