namespace DevisObseques.Api.Contrats;

public sealed record ContactRequete(string? Nom, string? Prenom, string? Email, string? Telephone);

public sealed record DefuntRequete(string? Nom, string? Prenom, DateOnly? DateNaissance, DateOnly? DateDeces);

public sealed record CreationDevisRequete(ContactRequete? Contact, DefuntRequete? Defunt, int RemisePourcentage = 0);

public sealed record AjoutLigneRequete(string? CodePrestation, int Quantite = 1);

public sealed record ModificationRemiseRequete(int RemisePourcentage);
