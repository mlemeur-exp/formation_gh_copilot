namespace DevisObseques.Api.Domaine;

public enum TypeErreur
{
    Introuvable,
    Invalide,
    Conflit,
}

public sealed record Erreur(TypeErreur Type, string Message);

/// <summary>
/// Résultat d'une opération métier. Les services ne lèvent pas d'exception
/// pour un cas métier attendu : ils renvoient un <see cref="Resultat{T}"/> en échec.
/// </summary>
public sealed class Resultat<T>
{
    private Resultat(T? valeur, Erreur? erreur)
    {
        Valeur = valeur;
        Erreur = erreur;
    }

    public T? Valeur { get; }
    public Erreur? Erreur { get; }
    public bool EstSucces => Erreur is null;

    public static Resultat<T> Succes(T valeur) => new(valeur, null);

    public static Resultat<T> Echec(TypeErreur type, string message) => new(default, new Erreur(type, message));
}
