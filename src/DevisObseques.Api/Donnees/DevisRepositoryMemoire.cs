using DevisObseques.Api.Domaine;

namespace DevisObseques.Api.Donnees;

/// <summary>
/// Stockage en mémoire : les données sont réinitialisées à chaque démarrage de l'API.
/// </summary>
public sealed class DevisRepositoryMemoire : IDevisRepository
{
    private readonly Lock _verrou = new();
    private readonly List<Devis> _devis = [];
    private int _prochainId = 1;

    public IReadOnlyList<Devis> Lister()
    {
        lock (_verrou)
        {
            return _devis.ToList();
        }
    }

    public Devis? Trouver(int id)
    {
        lock (_verrou)
        {
            return _devis.FirstOrDefault(devis => devis.Id == id);
        }
    }

    public Devis Ajouter(Devis devis)
    {
        lock (_verrou)
        {
            devis.Id = _prochainId++;
            _devis.Add(devis);
            return devis;
        }
    }
}
