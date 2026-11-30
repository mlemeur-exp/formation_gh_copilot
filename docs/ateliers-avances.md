# Ateliers – journée avancés

Chaque binôme travaille dans son propre dépôt, créé à partir de celui-ci (bouton « Use this template » ou copie fournie par le formateur). C'est nécessaire pour les ateliers 2 et 3, qui passent par des issues et des pull requests.

| Atelier | Sujet | Durée |
| --- | --- | --- |
| 1 | Instructions : avant, après | 30 min |
| 2 | Un agent de revue sécurité et RGPD | 40 min |
| 3 | Délégation asynchrone au cloud agent | 15 min le matin, 30 min l'après-midi |
| 4 | Brancher un serveur MCP | 30 min |
| 5 | Même tâche, deux stratégies | 30 min |
| 6 | Ramène ton ticket | 30 à 45 min |

## Conventions de l'équipe

Ces conventions sont respectées partout dans le code existant. Elles servent de matière première à l'atelier 1.

- Termes métier en français (`Devis`, `LigneDevis`, `CalculerDateValidite`), termes techniques en anglais (`Service`, `Repository`, `Endpoint`).
- Un cas métier attendu ne lève pas d'exception : le service renvoie un `Resultat<T>` en échec, converti en ProblemDetails par `VersHttp()`.
- Les messages d'erreur destinés à l'utilisateur sont en français.
- La date du jour vient de `TimeProvider`, jamais de `DateTime.Now`.
- Aucune donnée personnelle dans les journaux (règle R12).
- Les montants sont des `decimal`, arrondis selon la règle R6.
- Tests xUnit nommés `Methode_Contexte_ResultatAttendu`, structurés en trois blocs séparés par une ligne vide.
- Côté front : composants en `<script setup lang="ts">`, appels HTTP uniquement via `src/api/client.ts`, formatage via `src/utils/format.ts`.

## Atelier 1 – Instructions : avant, après

**Objectif.** Mesurer ce que des instructions de dépôt changent sur une même demande.

**Étape 1 – Avant.** Avec l'agent Agent, envoyez ce prompt témoin :

```text
Ajoute un endpoint qui duplique un devis existant. La copie est un nouveau brouillon daté d'aujourd'hui, avec les mêmes lignes. Ajoute les tests.
```

Relevez les écarts avec les conventions ci-dessus : exceptions, noms en anglais, `DateTime.Now`, données personnelles journalisées, nommage des tests. Gardez le diff de côté (`git stash -u`).

**Étape 2 – Instructions.** Rédigez `.github/copilot-instructions.md`. Restez court : une instruction utile est une règle que Copilot ne peut pas deviner en lisant deux fichiers. Si vous avez le temps, ajoutez un fichier `*.instructions.md` ciblé sur les tests ou sur le front.

**Étape 3 – Après.** Ouvrez une nouvelle conversation, renvoyez exactement le même prompt et comparez les deux diffs.

**Débrief.** Quelles instructions ont eu un effet visible ? Lesquelles n'ont rien changé ?

## Atelier 2 – Un agent de revue sécurité et RGPD

**Objectif.** Construire un outil de revue réutilisable et l'éprouver sur une pull request réelle.

**Étape 1.** Créez un custom agent (ou, à défaut, un prompt file) dédié à la revue sécurité et RGPD de ce dépôt. Il doit au minimum :

- connaître les règles R12 et R13 de [regles-metier.md](regles-metier.md) ;
- chercher les secrets en dur, les données personnelles dans les journaux, les fichiers exposés, les entrées non échappées ;
- classer ses constats par gravité et citer le fichier et la ligne ;
- ne rien modifier : il relit, il ne corrige pas.

**Étape 2.** Le formateur a ouvert dans votre dépôt une pull request « Export des contacts ». Lancez votre agent dessus.

**Étape 3.** Comparez vos constats avec ceux du binôme voisin, puis avec la liste du formateur. Améliorez votre agent pour qu'il trouve ce qu'il a manqué, et relancez-le.

**Variante.** Demandez aussi une revue à Copilot code review sur la même pull request et comparez.

## Atelier 3 – Délégation asynchrone au cloud agent

**Objectif.** Confier une tâche à un agent qui travaille sans vous, puis relire son travail comme celui d'un collègue.

**Le matin (15 min).** Créez une issue dans votre dépôt à partir d'un des sujets ci-dessous, complétez-la si nécessaire, puis assignez-la à Copilot. Reprenez le cours de la journée.

> **Sujet A – Filtrer et paginer la liste des devis.** `GET /api/devis` accepte les paramètres facultatifs `statut`, `page` (1 par défaut) et `taille` (20 par défaut, 100 au maximum). Une valeur invalide renvoie une erreur 400 avec un message en français. Critères d'acceptation : tests couvrant le filtre, la pagination et les valeurs invalides ; le front continue de fonctionner sans modification.

> **Sujet B – Modifier la quantité d'une ligne.** Nouvel endpoint `PUT /api/devis/{id}/lignes/{idLigne}` avec une quantité de 1 à 99. Seul un brouillon est modifiable (règle R8). Critères d'acceptation : tests du cas nominal, du devis non modifiable, de la ligne introuvable et de la quantité invalide ; la page de détail permet de changer la quantité.

> **Sujet C – Historique des statuts.** Chaque changement de statut d'un devis est enregistré avec sa date et renvoyé dans le détail du devis. Aucune donnée personnelle dans l'historique (règle R12). Critères d'acceptation : tests du cycle complet ; la page de détail affiche l'historique.

**L'après-midi (30 min).** Relisez la pull request produite :

1. La CI passe-t-elle ? Les tests ajoutés prouvent-ils vraiment le comportement ?
2. Les critères d'acceptation sont-ils tous couverts ? Y a-t-il des changements non demandés ?
3. Demandez les corrections en commentaire de revue plutôt qu'en les faisant vous-même.

**Débrief.** Qu'aurait-il fallu écrire dans l'issue pour obtenir une meilleure pull request du premier coup ?

## Atelier 4 – Brancher un serveur MCP

**Objectif.** Donner à Copilot l'accès à une source d'information externe, et savoir ce qu'on lui ouvre.

**Consigne.**

1. Ajoutez au dépôt un fichier `.vscode/mcp.json` déclarant le serveur indiqué par le formateur.
2. Démarrez le serveur depuis VS Code et listez les outils qu'il expose. Lesquels lisent, lesquels écrivent ?
3. Posez à l'agent Agent une question à laquelle il ne peut répondre correctement qu'avec ce serveur. Vérifiez dans le détail de la réponse que l'outil a bien été appelé.
4. Reposez la même question après avoir désactivé le serveur et comparez.

**Avant de brancher un serveur chez vous.** Qui l'édite ? Quelles données du dépôt ou du poste peut-il recevoir ? Ses outils peuvent-ils agir (écrire, supprimer, envoyer) ? Est-il autorisé par votre DSI ?

## Atelier 5 – Même tâche, deux stratégies

**Objectif.** Comparer deux façons de piloter l'agent sur une tâche de taille moyenne.

**Tâche.** Ajouter l'export d'un devis au format CSV : un endpoint `GET /api/devis/{id}/export` qui renvoie le fichier, et un bouton « Exporter » sur la page de détail. Le fichier contient les lignes et les totaux, sans aucune donnée personnelle.

**Organisation.** La moitié des binômes suit la stratégie A, l'autre la stratégie B.

- **Stratégie A – Direct.** Un seul prompt à l'agent Agent, puis des corrections au fil de l'eau.
- **Stratégie B – Plan d'abord.** Agent Plan, relecture et correction du plan, puis exécution par l'agent Agent.

**À mesurer.** Temps jusqu'à un résultat qui passe les tests, nombre d'allers-retours, crédits consommés, nombre de fichiers touchés sans nécessité, défauts trouvés à la relecture.

**Débrief.** Pour quelle taille de tâche le plan devient-il rentable ?

## Atelier 6 – Ramène ton ticket

Prenez un ticket réel de votre backlog et traitez-le avec la stratégie de votre choix. Avant de commencer, écrivez en deux lignes ce que vous déléguez à l'agent et ce que vous gardez pour vous.

En fin d'atelier, chaque binôme partage en une minute sa stratégie, ce qu'elle a coûté et ce qu'il referait autrement.
