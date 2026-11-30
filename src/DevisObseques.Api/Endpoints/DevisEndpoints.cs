using DevisObseques.Api.Contrats;
using DevisObseques.Api.Donnees;
using DevisObseques.Api.Services;

namespace DevisObseques.Api.Endpoints;

public static class DevisEndpoints
{
    public static IEndpointRouteBuilder MapDevisEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/prestations", (CataloguePrestations catalogue) => Results.Ok(catalogue.Lister()));

        var devis = app.MapGroup("/api/devis");

        devis.MapGet("/", (DevisService service) => Results.Ok(service.Lister()));

        devis.MapGet("/{id:int}", (int id, DevisService service) => service.Obtenir(id).VersHttp());

        devis.MapPost("/", (CreationDevisRequete requete, DevisService service) =>
            service.Creer(requete).VersHttp(cree => Results.Created($"/api/devis/{cree.Id}", cree)));

        devis.MapPost("/{id:int}/lignes", (int id, AjoutLigneRequete requete, DevisService service) =>
            service.AjouterLigne(id, requete).VersHttp());

        devis.MapDelete("/{id:int}/lignes/{idLigne:int}", (int id, int idLigne, DevisService service) =>
            service.SupprimerLigne(id, idLigne).VersHttp());

        devis.MapPut("/{id:int}/remise", (int id, ModificationRemiseRequete requete, DevisService service) =>
            service.ModifierRemise(id, requete).VersHttp());

        devis.MapPost("/{id:int}/envoyer", (int id, DevisService service) => service.Envoyer(id).VersHttp());

        devis.MapPost("/{id:int}/accepter", (int id, DevisService service) => service.Accepter(id).VersHttp());

        devis.MapPost("/{id:int}/refuser", (int id, DevisService service) => service.Refuser(id).VersHttp());

        return app;
    }
}
