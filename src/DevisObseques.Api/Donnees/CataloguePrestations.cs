using DevisObseques.Api.Domaine;

namespace DevisObseques.Api.Donnees;

/// <summary>
/// Catalogue des prestations. Données fictives, créées pour la formation.
/// </summary>
public sealed class CataloguePrestations
{
    private static readonly Prestation[] Prestations =
    [
        new("CER-ORG", "Organisation et coordination des obsèques", CategoriePrestation.Ceremonie, 480.00m, 20m),
        new("CER-MDC", "Maître de cérémonie", CategoriePrestation.Ceremonie, 210.00m, 20m),
        new("CER-SAL", "Salon de recueillement (par jour)", CategoriePrestation.Ceremonie, 95.50m, 20m),
        new("CRC-CHE", "Cercueil en chêne", CategoriePrestation.Cercueil, 1290.00m, 20m),
        new("CRC-PIN", "Cercueil en pin", CategoriePrestation.Cercueil, 745.25m, 20m),
        new("CRC-CAP", "Capiton", CategoriePrestation.Cercueil, 129.90m, 20m),
        new("TRA-COR", "Corbillard avec chauffeur", CategoriePrestation.Transport, 340.25m, 10m),
        new("TRA-POR", "Porteur (par personne)", CategoriePrestation.Transport, 78.00m, 10m),
        new("TRA-KM", "Transport au-delà de 30 km (par km)", CategoriePrestation.Transport, 1.85m, 10m),
        new("MAR-GRA", "Gravure sur monument (par lettre)", CategoriePrestation.Marbrerie, 6.40m, 20m),
        new("MAR-PLA", "Plaque commémorative", CategoriePrestation.Marbrerie, 89.00m, 20m),
        new("FLE-GER", "Gerbe de fleurs", CategoriePrestation.Fleurs, 115.00m, 20m),
        new("FLE-COU", "Coussin de fleurs", CategoriePrestation.Fleurs, 84.50m, 20m),
        new("DEM-ADM", "Démarches administratives", CategoriePrestation.Demarches, 160.00m, 20m),
        new("DEM-TAX", "Taxe municipale avancée pour le compte de la famille", CategoriePrestation.Demarches, 58.00m, 0m, Remisable: false),
        new("DEM-VAC", "Vacation de police avancée pour le compte de la famille", CategoriePrestation.Demarches, 25.00m, 0m, Remisable: false),
    ];

    public IReadOnlyList<Prestation> Lister() => Prestations;

    public Prestation? Trouver(string code) =>
        Prestations.FirstOrDefault(prestation => string.Equals(prestation.Code, code, StringComparison.OrdinalIgnoreCase));
}
