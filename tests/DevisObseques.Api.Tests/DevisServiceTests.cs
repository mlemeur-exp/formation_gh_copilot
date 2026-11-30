using DevisObseques.Api.Contrats;
using DevisObseques.Api.Donnees;
using DevisObseques.Api.Domaine;
using DevisObseques.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace DevisObseques.Api.Tests;

public class DevisServiceTests
{
    private static readonly DateOnly Aujourdhui = new(2026, 3, 10);

    private readonly DevisRepositoryMemoire _repository = new();
    private readonly DevisService _service;

    public DevisServiceTests()
    {
        _service = new DevisService(
            _repository,
            new CataloguePrestations(),
            new CalculateurDevis(),
            new HorlogeFixe(Aujourdhui),
            NullLogger<DevisService>.Instance);
    }

    [Fact]
    public void Obtenir_DevisInexistant_RenvoieUneErreurIntrouvable()
    {
        var resultat = _service.Obtenir(42);

        Assert.False(resultat.EstSucces);
        Assert.Equal(TypeErreur.Introuvable, resultat.Erreur!.Type);
    }

    [Fact]
    public void AjouterLigne_DevisAccepte_RenvoieUneErreurConflit()
    {
        var devis = _repository.Ajouter(Fabrique.Devis(statut: StatutDevis.Accepte));

        var resultat = _service.AjouterLigne(devis.Id, new AjoutLigneRequete("FLE-GER"));

        Assert.False(resultat.EstSucces);
        Assert.Equal(TypeErreur.Conflit, resultat.Erreur!.Type);
    }

    [Fact]
    public void AjouterLigne_PrestationDejaPresente_AugmenteLaQuantite()
    {
        var devis = _repository.Ajouter(Fabrique.Devis());
        _service.AjouterLigne(devis.Id, new AjoutLigneRequete("TRA-POR", 2));

        var resultat = _service.AjouterLigne(devis.Id, new AjoutLigneRequete("TRA-POR", 2));

        var ligne = Assert.Single(resultat.Valeur!.Lignes);
        Assert.Equal(4, ligne.Quantite);
    }
}
