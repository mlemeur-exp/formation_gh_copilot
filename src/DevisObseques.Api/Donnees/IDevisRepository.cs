using DevisObseques.Api.Domaine;

namespace DevisObseques.Api.Donnees;

public interface IDevisRepository
{
    IReadOnlyList<Devis> Lister();

    Devis? Trouver(int id);

    /// <summary>Enregistre un nouveau devis et lui attribue son identifiant.</summary>
    Devis Ajouter(Devis devis);
}
