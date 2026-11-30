using DevisObseques.Api.Domaine;

namespace DevisObseques.Api.Contrats;

public sealed record DevisResume(
    int Id,
    string Numero,
    DateOnly DateCreation,
    DateOnly DateValidite,
    StatutDevis Statut,
    string NomFamille,
    decimal TotalTTC,
    bool EstExpire);

public sealed record LigneDevisReponse(
    int Id,
    string CodePrestation,
    string Libelle,
    CategoriePrestation Categorie,
    int Quantite,
    decimal PrixUnitaireHT,
    decimal TauxTva,
    bool Remisable,
    decimal MontantHT);

public sealed record DevisDetail(
    int Id,
    string Numero,
    DateOnly DateCreation,
    DateOnly DateValidite,
    StatutDevis Statut,
    bool EstExpire,
    Contact Contact,
    Defunt Defunt,
    int RemisePourcentage,
    IReadOnlyList<LigneDevisReponse> Lignes,
    TotauxDevis Totaux);
