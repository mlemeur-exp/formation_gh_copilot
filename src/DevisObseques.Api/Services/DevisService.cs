using System.Net.Mail;
using DevisObseques.Api.Contrats;
using DevisObseques.Api.Donnees;
using DevisObseques.Api.Domaine;

namespace DevisObseques.Api.Services;

public sealed class DevisService(
    IDevisRepository repository,
    CataloguePrestations catalogue,
    CalculateurDevis calculateur,
    TimeProvider horloge,
    ILogger<DevisService> logger)
{
    private DateOnly Aujourdhui => DateOnly.FromDateTime(horloge.GetLocalNow().DateTime);

    public IReadOnlyList<DevisResume> Lister() =>
        repository.Lister()
            .OrderByDescending(devis => devis.DateCreation)
            .Select(VersResume)
            .ToList();

    public Resultat<DevisDetail> Obtenir(int id)
    {
        var devis = repository.Trouver(id);
        return devis is null ? Introuvable(id) : Resultat<DevisDetail>.Succes(VersDetail(devis));
    }

    public Resultat<DevisDetail> Creer(CreationDevisRequete requete)
    {
        var erreur = Valider(requete);
        if (erreur is not null)
        {
            return Resultat<DevisDetail>.Echec(TypeErreur.Invalide, erreur);
        }

        var aujourdhui = Aujourdhui;
        var devis = new Devis
        {
            Numero = string.Empty,
            DateCreation = aujourdhui,
            DateValidite = CalculateurDevis.CalculerDateValidite(aujourdhui),
            Contact = new Contact(
                requete.Contact!.Nom!.Trim(),
                requete.Contact.Prenom!.Trim(),
                requete.Contact.Email!.Trim(),
                requete.Contact.Telephone?.Trim() ?? string.Empty),
            Defunt = new Defunt(
                requete.Defunt!.Nom!.Trim(),
                requete.Defunt.Prenom!.Trim(),
                requete.Defunt.DateNaissance!.Value,
                requete.Defunt.DateDeces!.Value),
            RemisePourcentage = requete.RemisePourcentage,
        };

        repository.Ajouter(devis);
        devis.Numero = FormaterNumero(aujourdhui.Year, devis.Id);

        // Aucune donnée personnelle dans les journaux : uniquement l'identifiant et le numéro.
        logger.LogInformation("Devis {DevisId} créé sous le numéro {Numero}", devis.Id, devis.Numero);

        return Resultat<DevisDetail>.Succes(VersDetail(devis));
    }

    public Resultat<DevisDetail> AjouterLigne(int id, AjoutLigneRequete requete)
    {
        var devis = repository.Trouver(id);
        if (devis is null)
        {
            return Introuvable(id);
        }

        if (devis.Statut != StatutDevis.Brouillon)
        {
            return NonModifiable(devis);
        }

        if (requete.Quantite < 1)
        {
            return Resultat<DevisDetail>.Echec(TypeErreur.Invalide, "La quantité doit être supérieure ou égale à 1.");
        }

        var prestation = string.IsNullOrWhiteSpace(requete.CodePrestation) ? null : catalogue.Trouver(requete.CodePrestation);
        if (prestation is null)
        {
            return Resultat<DevisDetail>.Echec(TypeErreur.Invalide, "La prestation demandée n'existe pas dans le catalogue.");
        }

        var existante = devis.Lignes.FirstOrDefault(ligne => ligne.CodePrestation == prestation.Code);
        if (existante is not null)
        {
            existante.Quantite += requete.Quantite;
        }
        else
        {
            devis.Lignes.Add(new LigneDevis
            {
                Id = devis.Lignes.Count == 0 ? 1 : devis.Lignes.Max(ligne => ligne.Id) + 1,
                CodePrestation = prestation.Code,
                Libelle = prestation.Libelle,
                Categorie = prestation.Categorie,
                Quantite = requete.Quantite,
                PrixUnitaireHT = prestation.PrixUnitaireHT,
                TauxTva = prestation.TauxTva,
                Remisable = prestation.Remisable,
            });
        }

        return Resultat<DevisDetail>.Succes(VersDetail(devis));
    }

    public Resultat<DevisDetail> SupprimerLigne(int id, int idLigne)
    {
        var devis = repository.Trouver(id);
        if (devis is null)
        {
            return Introuvable(id);
        }

        if (devis.Statut != StatutDevis.Brouillon)
        {
            return NonModifiable(devis);
        }

        var ligne = devis.Lignes.FirstOrDefault(candidate => candidate.Id == idLigne);
        if (ligne is null)
        {
            return Resultat<DevisDetail>.Echec(TypeErreur.Introuvable, $"La ligne {idLigne} n'existe pas dans le devis {devis.Numero}.");
        }

        devis.Lignes.Remove(ligne);
        return Resultat<DevisDetail>.Succes(VersDetail(devis));
    }

    public Resultat<DevisDetail> ModifierRemise(int id, ModificationRemiseRequete requete)
    {
        var devis = repository.Trouver(id);
        if (devis is null)
        {
            return Introuvable(id);
        }

        if (devis.Statut != StatutDevis.Brouillon)
        {
            return NonModifiable(devis);
        }

        var erreur = ValiderRemise(requete.RemisePourcentage);
        if (erreur is not null)
        {
            return Resultat<DevisDetail>.Echec(TypeErreur.Invalide, erreur);
        }

        devis.RemisePourcentage = requete.RemisePourcentage;
        return Resultat<DevisDetail>.Succes(VersDetail(devis));
    }

    public Resultat<DevisDetail> Envoyer(int id)
    {
        var devis = repository.Trouver(id);
        if (devis is null)
        {
            return Introuvable(id);
        }

        if (devis.Statut != StatutDevis.Brouillon)
        {
            return Resultat<DevisDetail>.Echec(TypeErreur.Conflit, $"Le devis {devis.Numero} a déjà été envoyé.");
        }

        if (devis.Lignes.Count == 0)
        {
            return Resultat<DevisDetail>.Echec(TypeErreur.Invalide, "Un devis sans prestation ne peut pas être envoyé.");
        }

        return ChangerStatut(devis, StatutDevis.Envoye);
    }

    public Resultat<DevisDetail> Accepter(int id) => Repondre(id, StatutDevis.Accepte);

    public Resultat<DevisDetail> Refuser(int id) => Repondre(id, StatutDevis.Refuse);

    internal static string FormaterNumero(int annee, int id) => $"DEV-{annee}-{id:0000}";

    private Resultat<DevisDetail> Repondre(int id, StatutDevis reponse)
    {
        var devis = repository.Trouver(id);
        if (devis is null)
        {
            return Introuvable(id);
        }

        if (devis.Statut != StatutDevis.Envoye)
        {
            return Resultat<DevisDetail>.Echec(TypeErreur.Conflit, $"Le devis {devis.Numero} n'est pas en attente de réponse.");
        }

        if (reponse == StatutDevis.Accepte && calculateur.EstExpire(devis, Aujourdhui))
        {
            return Resultat<DevisDetail>.Echec(TypeErreur.Conflit, $"Le devis {devis.Numero} a expiré et ne peut plus être accepté.");
        }

        return ChangerStatut(devis, reponse);
    }

    private Resultat<DevisDetail> ChangerStatut(Devis devis, StatutDevis statut)
    {
        devis.Statut = statut;
        logger.LogInformation("Devis {DevisId} passé au statut {Statut}", devis.Id, statut);
        return Resultat<DevisDetail>.Succes(VersDetail(devis));
    }

    private string? Valider(CreationDevisRequete requete)
    {
        if (requete.Contact is null
            || string.IsNullOrWhiteSpace(requete.Contact.Nom)
            || string.IsNullOrWhiteSpace(requete.Contact.Prenom))
        {
            return "Le nom et le prénom du contact sont obligatoires.";
        }

        if (string.IsNullOrWhiteSpace(requete.Contact.Email) || !MailAddress.TryCreate(requete.Contact.Email.Trim(), out _))
        {
            return "L'adresse e-mail du contact est invalide.";
        }

        if (requete.Defunt is null
            || string.IsNullOrWhiteSpace(requete.Defunt.Nom)
            || string.IsNullOrWhiteSpace(requete.Defunt.Prenom))
        {
            return "Le nom et le prénom du défunt sont obligatoires.";
        }

        if (requete.Defunt.DateNaissance is not { } naissance || requete.Defunt.DateDeces is not { } deces)
        {
            return "Les dates de naissance et de décès sont obligatoires.";
        }

        if (deces < naissance)
        {
            return "La date de décès ne peut pas précéder la date de naissance.";
        }

        if (deces > Aujourdhui)
        {
            return "La date de décès ne peut pas être dans le futur.";
        }

        return ValiderRemise(requete.RemisePourcentage);
    }

    private static string? ValiderRemise(int remisePourcentage) =>
        remisePourcentage is < 0 or > CalculateurDevis.RemiseMaximalePourcentage
            ? $"La remise doit être comprise entre 0 et {CalculateurDevis.RemiseMaximalePourcentage} %."
            : null;

    private static Resultat<DevisDetail> Introuvable(int id) =>
        Resultat<DevisDetail>.Echec(TypeErreur.Introuvable, $"Le devis {id} n'existe pas.");

    private static Resultat<DevisDetail> NonModifiable(Devis devis) =>
        Resultat<DevisDetail>.Echec(TypeErreur.Conflit, $"Le devis {devis.Numero} n'est plus modifiable : seul un brouillon peut être modifié.");

    private DevisResume VersResume(Devis devis) => new(
        devis.Id,
        devis.Numero,
        devis.DateCreation,
        devis.DateValidite,
        devis.Statut,
        devis.Contact.Nom,
        calculateur.Calculer(devis).TotalTTC,
        calculateur.EstExpire(devis, Aujourdhui));

    private DevisDetail VersDetail(Devis devis) => new(
        devis.Id,
        devis.Numero,
        devis.DateCreation,
        devis.DateValidite,
        devis.Statut,
        calculateur.EstExpire(devis, Aujourdhui),
        devis.Contact,
        devis.Defunt,
        devis.RemisePourcentage,
        devis.Lignes
            .Select(ligne => new LigneDevisReponse(
                ligne.Id,
                ligne.CodePrestation,
                ligne.Libelle,
                ligne.Categorie,
                ligne.Quantite,
                ligne.PrixUnitaireHT,
                ligne.TauxTva,
                ligne.Remisable,
                ligne.Quantite * ligne.PrixUnitaireHT))
            .ToList(),
        calculateur.Calculer(devis));
}
