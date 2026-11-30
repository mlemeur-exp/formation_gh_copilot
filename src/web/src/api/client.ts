import type { CreationDevis, DevisDetail, DevisResume, Prestation } from '../types'

/** Erreur renvoyée par l'API, avec le message destiné à l'utilisateur. */
export class ErreurApi extends Error {
  constructor(
    message: string,
    public readonly statut: number,
  ) {
    super(message)
  }
}

async function appeler<T>(chemin: string, options?: RequestInit): Promise<T> {
  const reponse = await fetch(`/api${chemin}`, {
    headers: { 'Content-Type': 'application/json' },
    ...options,
  })

  if (!reponse.ok) {
    // L'API répond au format ProblemDetails : le champ "detail" contient le message métier.
    const probleme = await reponse.json().catch(() => null)
    throw new ErreurApi(probleme?.detail ?? 'Une erreur inattendue est survenue.', reponse.status)
  }

  return reponse.json() as Promise<T>
}

const poster = <T>(chemin: string, corps?: unknown) =>
  appeler<T>(chemin, { method: 'POST', body: corps === undefined ? undefined : JSON.stringify(corps) })

export const api = {
  listerPrestations: () => appeler<Prestation[]>('/prestations'),
  listerDevis: () => appeler<DevisResume[]>('/devis'),
  obtenirDevis: (id: number) => appeler<DevisDetail>(`/devis/${id}`),
  creerDevis: (devis: CreationDevis) => poster<DevisDetail>('/devis', devis),
  ajouterLigne: (id: number, codePrestation: string, quantite: number) =>
    poster<DevisDetail>(`/devis/${id}/lignes`, { codePrestation, quantite }),
  supprimerLigne: (id: number, idLigne: number) =>
    appeler<DevisDetail>(`/devis/${id}/lignes/${idLigne}`, { method: 'DELETE' }),
  modifierRemise: (id: number, remisePourcentage: number) =>
    appeler<DevisDetail>(`/devis/${id}/remise`, { method: 'PUT', body: JSON.stringify({ remisePourcentage }) }),
  envoyer: (id: number) => poster<DevisDetail>(`/devis/${id}/envoyer`),
  accepter: (id: number) => poster<DevisDetail>(`/devis/${id}/accepter`),
  refuser: (id: number) => poster<DevisDetail>(`/devis/${id}/refuser`),
}
