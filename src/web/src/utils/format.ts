import type { CategoriePrestation, StatutDevis } from '../types'

const formatMontant = new Intl.NumberFormat('fr-FR', { style: 'currency', currency: 'EUR' })
const formatDate = new Intl.DateTimeFormat('fr-FR', { dateStyle: 'medium', timeZone: 'UTC' })

export function formaterMontant(montant: number): string {
  return formatMontant.format(montant)
}

/** Formate une date ISO (AAAA-MM-JJ) renvoyée par l'API. */
export function formaterDate(dateIso: string): string {
  return formatDate.format(new Date(`${dateIso}T00:00:00Z`))
}

export function formaterTaux(taux: number): string {
  return `${taux.toLocaleString('fr-FR')} %`
}

const libellesStatut: Record<StatutDevis, string> = {
  Brouillon: 'Brouillon',
  Envoye: 'Envoyé',
  Accepte: 'Accepté',
  Refuse: 'Refusé',
}

export function libelleStatut(statut: StatutDevis): string {
  return libellesStatut[statut]
}

const libellesCategorie: Record<CategoriePrestation, string> = {
  Ceremonie: 'Cérémonie',
  Cercueil: 'Cercueil',
  Transport: 'Transport',
  Marbrerie: 'Marbrerie',
  Fleurs: 'Fleurs',
  Demarches: 'Démarches',
}

export function libelleCategorie(categorie: CategoriePrestation): string {
  return libellesCategorie[categorie]
}
