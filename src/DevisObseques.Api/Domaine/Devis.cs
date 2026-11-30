namespace DevisObseques.Api.Domaine;

public enum StatutDevis
{
    Brouillon,
    Envoye,
    Accepte,
    Refuse,
}

/// <summary>Personne de la famille qui demande le devis.</summary>
public sealed record Contact(string Nom, string Prenom, string Email, string Telephone);

public sealed record Defunt(string Nom, string Prenom, DateOnly DateNaissance, DateOnly DateDeces);

public sealed class Devis
{
    public int Id { get; set; }
    public required string Numero { get; set; }
    public DateOnly DateCreation { get; init; }
    public DateOnly DateValidite { get; init; }
    public StatutDevis Statut { get; set; } = StatutDevis.Brouillon;
    public required Contact Contact { get; init; }
    public required Defunt Defunt { get; init; }
    public int RemisePourcentage { get; set; }
    public List<LigneDevis> Lignes { get; } = [];
}
