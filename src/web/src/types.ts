export type StatutDevis = 'Brouillon' | 'Envoye' | 'Accepte' | 'Refuse'

export type CategoriePrestation = 'Ceremonie' | 'Cercueil' | 'Transport' | 'Marbrerie' | 'Fleurs' | 'Demarches'

export interface Prestation {
  code: string
  libelle: string
  categorie: CategoriePrestation
  prixUnitaireHT: number
  tauxTva: number
  remisable: boolean
}

export interface DevisResume {
  id: number
  numero: string
  dateCreation: string
  dateValidite: string
  statut: StatutDevis
  nomFamille: string
  totalTTC: number
  estExpire: boolean
}

export interface Contact {
  nom: string
  prenom: string
  email: string
  telephone: string
}

export interface Defunt {
  nom: string
  prenom: string
  dateNaissance: string
  dateDeces: string
}

export interface LigneDevis {
  id: number
  codePrestation: string
  libelle: string
  categorie: CategoriePrestation
  quantite: number
  prixUnitaireHT: number
  tauxTva: number
  remisable: boolean
  montantHT: number
}

export interface LigneTva {
  taux: number
  baseHT: number
  montant: number
}

export interface TotauxDevis {
  totalBrutHT: number
  totalRemise: number
  totalNetHT: number
  tva: LigneTva[]
  totalTva: number
  totalTTC: number
}

export interface DevisDetail {
  id: number
  numero: string
  dateCreation: string
  dateValidite: string
  statut: StatutDevis
  estExpire: boolean
  contact: Contact
  defunt: Defunt
  remisePourcentage: number
  lignes: LigneDevis[]
  totaux: TotauxDevis
}

export interface CreationDevis {
  contact: Contact
  defunt: Defunt
  remisePourcentage: number
}
