# Ateliers – journée débutants

Chaque atelier se fait en binôme : une personne au clavier, l'autre relit et questionne, puis on inverse à l'atelier suivant. Travaillez sur une branche `atelier/<prenom>`.

| Atelier | Sujet | Durée |
| --- | --- | --- |
| 1 | Découvrir un dépôt inconnu | 20 min |
| 2 | Prompt vague contre prompt précis | 20 min |
| 3 | Le bug caché | 30 min |
| 4 | Chasse aux erreurs | 20 min |
| 5 | Une fonctionnalité de bout en bout | 40 min |
| 6 | Ramène ton ticket | 30 à 45 min |

## Atelier 1 – Découvrir un dépôt inconnu

**Objectif.** Utiliser l'agent Ask pour comprendre un code que vous n'avez jamais vu, et vérifier ses réponses.

**Consigne.** Sans lire le code vous-même au préalable, répondez aux cinq questions avec l'agent Ask. Pour chaque réponse, ouvrez le fichier cité et vérifiez que Copilot dit vrai.

1. Où est calculé le total TTC d'un devis, et dans quel ordre les calculs sont-ils faits ?
2. Que répond l'API si on ajoute une prestation à un devis déjà accepté ? Quel code HTTP, quel message ?
3. Quels taux de TVA existent, et d'où viennent-ils ?
4. En développement, comment le front Vue joint-il l'API ?
5. Où sont stockés les devis ? Que se passe-t-il au redémarrage de l'API ?

**À retenir.** Notez pour le débrief une réponse où Copilot a été imprécis ou a affirmé quelque chose que le code ne confirme pas.

## Atelier 2 – Prompt vague contre prompt précis

**Objectif.** Mesurer l'effet du contexte et des contraintes sur le résultat.

**Étape 1.** Avec l'agent Agent, envoyez exactement ce prompt, puis observez ce qui est produit sans rien corriger :

```text
Ajoute un filtre sur la liste des devis.
```

Notez ce que Copilot a décidé à votre place : filtre sur quoi, côté front ou côté API, quel composant, quel style.

**Étape 2.** Annulez les modifications (`git restore .` et `git clean -fd`), ouvrez une nouvelle conversation et rédigez votre propre prompt pour ce besoin :

> Sur la page de liste, l'utilisateur veut filtrer les devis par statut à l'aide d'une liste déroulante, avec un choix « Tous » par défaut. Le filtrage se fait dans le navigateur, sans nouvel appel à l'API. Les libellés des statuts sont ceux déjà affichés dans le tableau.

Un prompt précis indique le fichier concerné, le comportement attendu, ce qu'il ne faut pas toucher et la façon de vérifier.

**Étape 3.** Comparez les deux résultats : nombre de fichiers modifiés, respect de l'existant, temps passé à corriger.

## Atelier 3 – Le bug caché

**Objectif.** Faire écrire des tests à partir d'une spécification, et non à partir du code.

**Contexte.** Le calcul des devis contient au moins un écart avec les règles de [regles-metier.md](regles-metier.md). Les tests existants passent tous.

**Consigne.**

1. Demandez à Copilot d'écrire les tests unitaires de `CalculateurDevis` à partir des règles R1 à R6 et R10, en ajoutant le fichier des règles au contexte du chat.
2. Lancez `dotnet test`. Au moins un test doit échouer.
3. Pour chaque test en échec, décidez qui a raison : le test, le code ou la règle. Corrigez ensuite ce qui doit l'être.
4. Relancez les tests jusqu'à ce que tout passe.

**Piège à éviter.** Si vous demandez « écris les tests de cette classe » sans fournir les règles, Copilot décrit le comportement actuel du code, bug compris, et tous les tests passent. Essayez si vous avez le temps : la différence est le point clé de l'atelier.

## Atelier 4 – Chasse aux erreurs

**Objectif.** Relire un code généré avec un regard critique.

**Contexte.** Le fichier [`exercices/chasse-aux-erreurs/ExportDevisService.cs`](../exercices/chasse-aux-erreurs/ExportDevisService.cs) a été produit par un assistant à partir d'un prompt d'une ligne. Il a l'air correct. Il contient au moins quatre problèmes.

**Consigne.**

1. Pendant dix minutes, relisez le fichier sans Copilot et listez les problèmes que vous trouvez.
2. Demandez ensuite à l'agent Ask de relire le fichier au regard des règles R12 et R13 de [regles-metier.md](regles-metier.md).
3. Comparez les deux listes : qu'avez-vous vu que Copilot a manqué, et inversement ?

## Atelier 5 – Une fonctionnalité de bout en bout

**Objectif.** Enchaîner les agents Plan puis Agent sur une évolution qui touche l'API et le front.

**Besoin.** Le conseiller veut renseigner le lieu de la cérémonie sur un devis.

- Champ texte facultatif, 100 caractères au maximum.
- Saisi à la création du devis, affiché sur la page de détail.
- Une valeur trop longue est refusée par l'API avec un message en français.
- Un test couvre le cas accepté et le cas refusé.

**Consigne.**

1. Avec l'agent Plan, obtenez un plan. Relisez-le et corrigez-le avant de lancer quoi que ce soit : fichiers concernés, ordre, tests.
2. Passez à l'agent Agent pour exécuter le plan.
3. Vérifiez : `dotnet test`, `npm run build`, puis un essai dans le navigateur.
4. Relisez le diff complet avant de faire votre commit.

## Atelier 6 – Ramène ton ticket

Prenez un ticket réel de votre backlog, de petite taille, et traitez-le avec ce que vous avez appris aujourd'hui : exploration avec Ask, plan, exécution, relecture.

Si vous ne pouvez pas travailler sur votre code pendant la session, choisissez une évolution dans ce dépôt, par exemple :

- afficher le nombre de devis par statut en haut de la liste ;
- permettre de modifier la quantité d'une ligne sans la retirer ;
- refuser l'ajout d'une prestation en quantité supérieure à 99.

En fin d'atelier, chaque binôme partage en une minute ce qui a bien marché et ce qui a coincé.
