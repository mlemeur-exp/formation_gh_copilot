using DevisObseques.Api.Domaine;

namespace DevisObseques.Api.Endpoints;

public static class ResultatExtensions
{
    /// <summary>Convertit un résultat métier en réponse HTTP (ProblemDetails en cas d'échec).</summary>
    public static IResult VersHttp<T>(this Resultat<T> resultat, Func<T, IResult>? succes = null)
    {
        if (resultat.EstSucces)
        {
            return succes is null ? Results.Ok(resultat.Valeur) : succes(resultat.Valeur!);
        }

        var erreur = resultat.Erreur!;
        var (statut, titre) = erreur.Type switch
        {
            TypeErreur.Introuvable => (StatusCodes.Status404NotFound, "Ressource introuvable"),
            TypeErreur.Conflit => (StatusCodes.Status409Conflict, "Opération impossible dans l'état actuel"),
            _ => (StatusCodes.Status400BadRequest, "Requête invalide"),
        };

        return Results.Problem(detail: erreur.Message, statusCode: statut, title: titre);
    }
}
