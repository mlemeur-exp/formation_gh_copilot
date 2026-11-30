import { onBeforeUnmount, ref, watch, type Ref } from 'vue'

/**
 * Renvoie un nombre qui rejoint progressivement la valeur cible à chaque fois qu'elle change.
 * Sert à faire « défiler » un montant au lieu de le remplacer d'un coup.
 * Si l'utilisateur a demandé moins d'animations, la valeur est mise à jour immédiatement.
 */
export function useNombreAnime(cible: () => number, dureeMs = 700): Ref<number> {
  const affiche = ref(0)
  let animation = 0

  const sansAnimation = () => window.matchMedia('(prefers-reduced-motion: reduce)').matches

  watch(
    cible,
    (arrivee) => {
      cancelAnimationFrame(animation)
      if (sansAnimation()) {
        affiche.value = arrivee
        return
      }

      const depart = affiche.value
      const debut = performance.now()

      const avancer = (maintenant: number) => {
        const progression = Math.min((maintenant - debut) / dureeMs, 1)
        // Ralentit en fin de course : le montant se pose au lieu de s'arrêter net.
        const adoucie = 1 - Math.pow(1 - progression, 3)
        affiche.value = depart + (arrivee - depart) * adoucie
        if (progression < 1) {
          animation = requestAnimationFrame(avancer)
        } else {
          affiche.value = arrivee
        }
      }

      animation = requestAnimationFrame(avancer)
    },
    { immediate: true },
  )

  onBeforeUnmount(() => cancelAnimationFrame(animation))

  return affiche
}
