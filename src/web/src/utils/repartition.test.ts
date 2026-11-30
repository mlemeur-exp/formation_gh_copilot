import { describe, expect, it } from 'vitest'
import type { CategoriePrestation, LigneDevis } from '../types'
import { repartirParCategorie } from './repartition'

function ligne(categorie: CategoriePrestation, montantHT: number): LigneDevis {
  return {
    id: 1,
    codePrestation: 'TEST',
    libelle: 'Prestation de test',
    categorie,
    quantite: 1,
    prixUnitaireHT: montantHT,
    tauxTva: 20,
    remisable: true,
    montantHT,
  }
}

describe('repartirParCategorie', () => {
  it('renvoie une liste vide pour un devis sans ligne', () => {
    expect(repartirParCategorie([])).toEqual([])
  })

  it('additionne les lignes d’une même catégorie et trie par montant décroissant', () => {
    const parts = repartirParCategorie([ligne('Transport', 100), ligne('Cercueil', 600), ligne('Transport', 300)])

    expect(parts.map((part) => part.categorie)).toEqual(['Cercueil', 'Transport'])
    expect(parts[1].montantHT).toBe(400)
  })

  it('calcule la part de chaque catégorie dans le total', () => {
    const parts = repartirParCategorie([ligne('Cercueil', 750), ligne('Fleurs', 250)])

    expect(parts[0].pourcentage).toBe(75)
    expect(parts[1].pourcentage).toBe(25)
  })

  it('additionne sans erreur d’arrondi', () => {
    const parts = repartirParCategorie([ligne('Fleurs', 0.1), ligne('Fleurs', 0.2)])

    expect(parts[0].montantHT).toBe(0.3)
  })
})
