import type { CategoriePrestation, LigneDevis } from '../types'

export interface PartCategorie {
  categorie: CategoriePrestation
  montantHT: number
  /** Part du total brut HT, de 0 à 100. */
  pourcentage: number
}

/**
 * Regroupe les lignes d'un devis par catégorie, de la plus coûteuse à la moins coûteuse.
 * Les montants sont additionnés en centimes pour éviter les erreurs d'arrondi des nombres flottants.
 */
export function repartirParCategorie(lignes: LigneDevis[]): PartCategorie[] {
  const centimesParCategorie = new Map<CategoriePrestation, number>()
  for (const ligne of lignes) {
    const centimes = Math.round(ligne.montantHT * 100)
    centimesParCategorie.set(ligne.categorie, (centimesParCategorie.get(ligne.categorie) ?? 0) + centimes)
  }

  const total = [...centimesParCategorie.values()].reduce((somme, centimes) => somme + centimes, 0)

  return [...centimesParCategorie.entries()]
    .map(([categorie, centimes]) => ({
      categorie,
      montantHT: centimes / 100,
      pourcentage: total === 0 ? 0 : (centimes / total) * 100,
    }))
    .sort((a, b) => b.montantHT - a.montantHT)
}
