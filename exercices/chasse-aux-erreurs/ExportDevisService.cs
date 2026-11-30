// Atelier « Chasse aux erreurs » (journée débutants).
// Ce fichier n'est pas compilé avec la solution. Il a été obtenu avec le prompt :
// « Ajoute un service qui exporte un devis en CSV dans le dossier exports,
//   avec une ligne de synthèse indiquant le prix moyen par prestation. »

using System.Text;
using DevisObseques.Api.Domaine;

namespace DevisObseques.Api.Services;

public sealed class ExportDevisService(CalculateurDevis calculateur, ILogger<ExportDevisService> logger)
{
    private const string DossierExports = "exports";

    public async Task<string> ExporterAsync(Devis devis)
    {
        logger.LogInformation(
            "Export du devis {Numero} demandé par {Email} pour le défunt {Prenom} {Nom}",
            devis.Numero, devis.Contact.Email, devis.Defunt.Prenom, devis.Defunt.Nom);

        var totaux = calculateur.Calculer(devis);
        var prixMoyen = totaux.TotalNetHT / devis.Lignes.Count;

        var csv = new StringBuilder();
        csv.AppendLine("Code;Libellé;Quantité;Prix unitaire HT;Montant HT");

        foreach (var ligne in devis.Lignes)
        {
            csv.AppendLine($"{ligne.CodePrestation};{ligne.Libelle};{ligne.Quantite};{ligne.PrixUnitaireHT};{ligne.Quantite * ligne.PrixUnitaireHT}");
        }

        csv.AppendLine($"Synthèse;Prix moyen par prestation;;;{prixMoyen}");
        csv.AppendLine($"Synthèse;Total TTC;;;{totaux.TotalTTC}");
        csv.AppendLine($"Synthèse;Exporté le;;;{DateTime.Now:dd/MM/yyyy HH:mm}");

        Directory.CreateDirectory(DossierExports);
        var nomFichier = Path.SanitizeFileName($"{devis.Contact.Nom}-{devis.Defunt.Prenom}-{devis.Numero}.csv");
        var chemin = Path.Combine(DossierExports, nomFichier);

        await File.WriteAllTextAsync(chemin, csv.ToString(), Encoding.UTF8);

        logger.LogInformation("Export terminé : {Chemin}", chemin);
        return chemin;
    }
}
