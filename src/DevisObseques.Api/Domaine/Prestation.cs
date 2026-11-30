namespace DevisObseques.Api.Domaine;

public enum CategoriePrestation
{
    Ceremonie,
    Cercueil,
    Transport,
    Marbrerie,
    Fleurs,
    Demarches,
}

/// <summary>
/// Prestation du catalogue. Les prix et les taux sont fictifs.
/// </summary>
public sealed record Prestation(
    string Code,
    string Libelle,
    CategoriePrestation Categorie,
    decimal PrixUnitaireHT,
    decimal TauxTva,
    bool Remisable = true);
