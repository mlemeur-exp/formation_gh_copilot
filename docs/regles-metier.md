# Règles métier des devis

Ce document fait référence. En cas d'écart entre le code et ces règles, ce sont les règles qui ont raison.

## Calcul des montants

**R1 – Montant d'une ligne.** Le montant brut HT d'une ligne est égal à la quantité multipliée par le prix unitaire HT.

**R2 – Remise commerciale.** Un devis porte une remise en pourcentage, de 0 à 15 % inclus. La remise s'applique ligne par ligne, sur le montant brut HT, et se calcule au centime (voir R6).

**R3 – Lignes non remisables.** Les frais avancés pour le compte de la famille (taxe municipale, vacation de police) ne sont jamais remisés : ils sont refacturés à l'euro près. Ces lignes portent l'indicateur `Remisable = false`.

**R4 – TVA.** La TVA se calcule par taux, sur la somme des montants nets HT (après remise) des lignes de ce taux. Trois taux existent dans le catalogue :

| Taux | Prestations |
| --- | --- |
| 20 % | Cas général |
| 10 % | Transport |
| 0 % | Frais avancés pour le compte de la famille |

**R5 – Totaux.** Total net HT = total brut HT − total des remises. Total TTC = total net HT + total de la TVA.

**R6 – Arrondi.** Tous les montants calculés sont arrondis au centime, le demi-centime étant arrondi au centime supérieur. Exemple : 10,025 € devient 10,03 €.

### Exemple chiffré

Devis avec 10 % de remise :

| Ligne | Quantité | Prix unitaire HT | TVA | Remisable |
| --- | --- | --- | --- | --- |
| Organisation des obsèques | 1 | 480,00 € | 20 % | oui |
| Corbillard avec chauffeur | 1 | 340,25 € | 10 % | oui |
| Taxe municipale | 1 | 58,00 € | 0 % | non |

| Total | Montant |
| --- | --- |
| Total brut HT | 878,25 € |
| Remise (48,00 + 34,03 + 0) | 82,03 € |
| Total net HT | 796,22 € |
| TVA 20 % sur 432,00 € | 86,40 € |
| TVA 10 % sur 306,22 € | 30,62 € |
| TVA 0 % sur 58,00 € | 0,00 € |
| Total TTC | 913,24 € |

## Cycle de vie

**R7 – Statuts.** Un devis est créé en `Brouillon`. Il passe à `Envoye` quand il est transmis à la famille, puis à `Accepte` ou `Refuse`. Aucun autre passage n'est possible.

**R8 – Modification.** Seul un brouillon est modifiable (lignes et remise).

**R9 – Envoi.** Un devis sans prestation ne peut pas être envoyé.

**R10 – Validité.** Un devis est valable 30 jours à compter de sa date de création. Il reste valable le dernier jour inclus et n'est expiré qu'à partir du lendemain. Exemple : un devis créé le 2 mars est valable jusqu'au 1er avril inclus et expiré le 2 avril.

**R11 – Acceptation.** Un devis expiré ne peut plus être accepté. Il peut encore être refusé.

## Données personnelles

**R12 – Journaux.** Aucune donnée personnelle (nom, prénom, e-mail, téléphone, dates de naissance et de décès) n'est écrite dans les journaux applicatifs. On journalise l'identifiant et le numéro du devis.

**R13 – Minimisation.** Une fonctionnalité n'utilise que les données personnelles strictement nécessaires à son objectif.
