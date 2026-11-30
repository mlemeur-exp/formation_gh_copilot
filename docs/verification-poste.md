# Vérification du poste

À faire la veille de la formation, sur le poste que vous utiliserez. Comptez dix minutes. Si une étape échoue, prévenez le formateur avant la session.

## 1. Outils

Chaque commande doit répondre sans erreur.

```bash
git --version
dotnet --version   # attendu : 10.x
node --version     # attendu : 22.x ou plus récent
npm --version
```

## 2. Dépôt

```bash
git clone <URL du dépôt communiquée par le formateur>
cd formation_gh_copilot
dotnet test FormationCopilot.slnx
cd src/web
npm install
npm test
```

Les tests .NET et les tests du front doivent tous passer.

## 3. Application

Lancez l'API puis le front, comme indiqué dans le [README](../README.md), et ouvrez http://localhost:5173. La liste doit afficher quatre devis.

## 4. GitHub Copilot

- VS Code est à jour (menu Aide, Rechercher les mises à jour).
- Vous êtes connecté à GitHub dans VS Code avec le compte qui porte votre licence Copilot.
- Dans la vue Chat, posez une question simple : « Que fait ce dépôt ? ». Copilot doit répondre.
- Dans un fichier `.cs`, commencez à taper une méthode : une suggestion grisée doit apparaître.

## 5. Groupe avancé uniquement

- Vous avez le droit de créer un dépôt dans l'organisation GitHub utilisée pour la formation.
- Vous voyez l'option d'assignation d'une issue à Copilot sur ce dépôt.
