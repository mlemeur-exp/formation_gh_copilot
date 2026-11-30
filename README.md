# Formation GitHub Copilot – dépôt d'exercice

Application de gestion de devis d'obsèques, construite pour servir de terrain d'exercice pendant la formation GitHub Copilot. Les deux groupes (débutants et avancés) travaillent sur cette même base.

> **Données fictives.** Les personnes, les prix et les taux de ce dépôt sont inventés pour la formation. N'y ajoutez jamais de données réelles de familles ou de défunts.

## Contenu

| Dossier | Contenu |
| --- | --- |
| `src/DevisObseques.Api` | API .NET 10 (minimal API, stockage en mémoire) |
| `tests/DevisObseques.Api.Tests` | Tests xUnit de l'API |
| `src/web` | Front Vue 3 + TypeScript (Vite) |
| `docs/regles-metier.md` | Règles de calcul et de gestion des devis |
| `docs/ateliers-debutants.md` | Énoncés de la journée débutants |
| `docs/ateliers-avances.md` | Énoncés de la journée avancés |
| `docs/verification-poste.md` | Vérifications à faire la veille de la formation |
| `exercices/` | Fichiers supports de certains ateliers (hors compilation) |

## Prérequis

- Git
- SDK .NET 10
- Node.js 22 ou plus récent
- VS Code à jour, avec GitHub Copilot activé et connecté à votre compte

Le détail des vérifications est dans [docs/verification-poste.md](docs/verification-poste.md).

## Lancer l'application

Dans un premier terminal, l'API (http://localhost:5080) :

```bash
dotnet run --project src/DevisObseques.Api
```

Dans un second terminal, le front (http://localhost:5173) :

```bash
cd src/web
npm install
npm run dev
```

Le front relaie les appels `/api` vers l'API. Les données sont rechargées à chaque démarrage de l'API.

## Lancer les tests

```bash
dotnet test FormationCopilot.slnx
cd src/web && npm test
```

## API en bref

| Méthode | Route | Rôle |
| --- | --- | --- |
| GET | `/api/prestations` | Catalogue des prestations |
| GET | `/api/devis` | Liste des devis |
| GET | `/api/devis/{id}` | Détail d'un devis avec ses totaux |
| POST | `/api/devis` | Création d'un devis (brouillon) |
| POST | `/api/devis/{id}/lignes` | Ajout d'une prestation |
| DELETE | `/api/devis/{id}/lignes/{idLigne}` | Retrait d'une prestation |
| PUT | `/api/devis/{id}/remise` | Modification de la remise |
| POST | `/api/devis/{id}/envoyer` | Envoi à la famille |
| POST | `/api/devis/{id}/accepter` | Acceptation par la famille |
| POST | `/api/devis/{id}/refuser` | Refus par la famille |

Les erreurs métier sont renvoyées au format ProblemDetails, avec un message en français dans le champ `detail`.

## Pendant la formation

- Travaillez sur une branche à votre nom ou à celui de votre binôme : `atelier/<prenom>`.
- Ne poussez pas sur `main`.
- Relisez toujours ce que Copilot propose avant de l'accepter.

### Tableau Atelier Copilot

L'extension de projet `.github/extensions/atelier-copilot` fournit un canvas Kanban dans Copilot App. Ouvrez « Atelier Copilot » pour créer et déplacer des cartes ; une liste de déplacement permet aussi de les changer de colonne sans glisser-déposer. La limite de deux cartes « En cours » est indicative : un avertissement apparaît si elle est dépassée. Seule la personne qui relit valide le passage en « Terminé ». L'agent utilise les actions du canvas et renseigne un résumé et les fichiers modifiés lors du passage en « À relire ».

Le tableau est conservé dans `docs/atelier-copilot-kanban.json` : partagez ses modifications par Git et résolvez les éventuels conflits comme pour tout fichier versionné. Deux worktrees ne sont pas synchronisés automatiquement. Ne saisissez **aucune donnée personnelle** dans les cartes, leurs critères, les résumés ou les liens : le rappel ne constitue pas un détecteur automatique de données personnelles. Après un arrêt brutal, si un fichier `docs/atelier-copilot-kanban.json.lock` subsiste et qu'aucune modification n'est en cours, supprimez-le avant de réessayer.
