import { describe, expect, it } from 'vitest'
import { formaterDate, formaterTaux, libelleStatut } from './format'

describe('format', () => {
  it('formate une date ISO en français', () => {
    expect(formaterDate('2026-03-02')).toBe('2 mars 2026')
  })

  it('formate un taux avec le symbole pour cent', () => {
    expect(formaterTaux(20)).toBe('20 %')
  })

  it('traduit le statut avec ses accents', () => {
    expect(libelleStatut('Envoye')).toBe('Envoyé')
  })
})
