using DevisObseques.Api.Domaine;
using DevisObseques.Api.Services;

namespace DevisObseques.Api.Donnees;

/// <summary>
/// Jeu de données de démonstration. Toutes les personnes sont inventées :
/// toute ressemblance avec des personnes réelles serait fortuite.
/// </summary>
public static class DonneesFictives
{
    public static void Charger(IDevisRepository repository, CataloguePrestations catalogue, DateOnly aujourdhui)
    {
        Ajouter(repository, catalogue, aujourdhui.AddDays(-3), StatutDevis.Brouillon, remise: 0,
            new Contact("Marchetti", "Élodie", "elodie.marchetti@exemple.test", "01 00 00 00 01"),
            new Defunt("Marchetti", "Lucien", new DateOnly(1938, 4, 12), aujourdhui.AddDays(-4)),
            ("CER-ORG", 1), ("CRC-PIN", 1), ("TRA-COR", 1), ("TRA-POR", 4), ("DEM-TAX", 1));

        Ajouter(repository, catalogue, aujourdhui.AddDays(-10), StatutDevis.Envoye, remise: 5,
            new Contact("Vasseur-Okoye", "Théo", "theo.vasseur@exemple.test", "01 00 00 00 02"),
            new Defunt("Vasseur", "Madeleine", new DateOnly(1945, 11, 2), aujourdhui.AddDays(-12)),
            ("CER-ORG", 1), ("CER-MDC", 1), ("CRC-CHE", 1), ("CRC-CAP", 1), ("TRA-COR", 1), ("FLE-GER", 2), ("DEM-ADM", 1), ("DEM-VAC", 2));

        Ajouter(repository, catalogue, aujourdhui.AddDays(-21), StatutDevis.Accepte, remise: 10,
            new Contact("Bellamine", "Sofia", "sofia.bellamine@exemple.test", "01 00 00 00 03"),
            new Defunt("Bellamine", "Hadrien", new DateOnly(1951, 7, 30), aujourdhui.AddDays(-23)),
            ("CER-ORG", 1), ("CER-SAL", 2), ("CRC-CHE", 1), ("TRA-COR", 1), ("TRA-POR", 4), ("MAR-PLA", 1), ("DEM-TAX", 1));

        Ajouter(repository, catalogue, aujourdhui.AddDays(-45), StatutDevis.Envoye, remise: 0,
            new Contact("Kerdoncuff", "Yann", "yann.kerdoncuff@exemple.test", "01 00 00 00 04"),
            new Defunt("Kerdoncuff", "Odette", new DateOnly(1933, 1, 19), aujourdhui.AddDays(-47)),
            ("CER-ORG", 1), ("CRC-PIN", 1), ("TRA-COR", 1), ("TRA-KM", 42), ("FLE-COU", 1));
    }

    private static void Ajouter(
        IDevisRepository repository,
        CataloguePrestations catalogue,
        DateOnly dateCreation,
        StatutDevis statut,
        int remise,
        Contact contact,
        Defunt defunt,
        params (string Code, int Quantite)[] lignes)
    {
        var devis = new Devis
        {
            Numero = string.Empty,
            DateCreation = dateCreation,
            DateValidite = CalculateurDevis.CalculerDateValidite(dateCreation),
            Statut = statut,
            Contact = contact,
            Defunt = defunt,
            RemisePourcentage = remise,
        };

        var idLigne = 1;
        foreach (var (code, quantite) in lignes)
        {
            var prestation = catalogue.Trouver(code)
                ?? throw new InvalidOperationException($"Prestation inconnue dans les données fictives : {code}");

            devis.Lignes.Add(new LigneDevis
            {
                Id = idLigne++,
                CodePrestation = prestation.Code,
                Libelle = prestation.Libelle,
                Categorie = prestation.Categorie,
                Quantite = quantite,
                PrixUnitaireHT = prestation.PrixUnitaireHT,
                TauxTva = prestation.TauxTva,
                Remisable = prestation.Remisable,
            });
        }

        repository.Ajouter(devis);
        devis.Numero = DevisService.FormaterNumero(dateCreation.Year, devis.Id);
    }
}
