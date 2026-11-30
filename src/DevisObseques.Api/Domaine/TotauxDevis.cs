namespace DevisObseques.Api.Domaine;

/// <summary>TVA d'un devis pour un taux donné.</summary>
public sealed record LigneTva(decimal Taux, decimal BaseHT, decimal Montant);

public sealed record TotauxDevis(
    decimal TotalBrutHT,
    decimal TotalRemise,
    decimal TotalNetHT,
    IReadOnlyList<LigneTva> Tva,
    decimal TotalTva,
    decimal TotalTTC);
