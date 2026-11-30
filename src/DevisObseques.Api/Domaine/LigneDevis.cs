namespace DevisObseques.Api.Domaine;

/// <summary>
/// Ligne d'un devis. Le libellé, le prix et le taux sont copiés du catalogue
/// au moment de l'ajout : une évolution du catalogue ne modifie pas un devis existant.
/// </summary>
public sealed class LigneDevis
{
    public int Id { get; set; }
    public required string CodePrestation { get; init; }
    public required string Libelle { get; init; }
    public CategoriePrestation Categorie { get; init; }
    public int Quantite { get; set; }
    public decimal PrixUnitaireHT { get; init; }
    public decimal TauxTva { get; init; }
    public bool Remisable { get; init; } = true;
}
