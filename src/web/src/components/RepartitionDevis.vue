<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import type { LigneDevis } from '../types'
import { formaterMontant, libelleCategorie } from '../utils/format'
import { repartirParCategorie } from '../utils/repartition'

const props = defineProps<{ lignes: LigneDevis[] }>()

const parts = computed(() => repartirParCategorie(props.lignes))

/** La plus grande catégorie occupe toute la largeur : les autres barres se lisent par rapport à elle. */
const montantMax = computed(() => parts.value[0]?.montantHT ?? 0)

// Les barres partent de zéro puis prennent leur largeur une fois le composant affiché.
const deployees = ref(false)
onMounted(() => requestAnimationFrame(() => (deployees.value = true)))

function largeur(montantHT: number): string {
  if (!deployees.value || montantMax.value === 0) return '0%'
  return `${(montantHT / montantMax.value) * 100}%`
}
</script>

<template>
  <TransitionGroup v-if="parts.length > 0" tag="ul" name="part" class="repartition">
    <li v-for="part in parts" :key="part.categorie">
      <span class="categorie">{{ libelleCategorie(part.categorie) }}</span>
      <span class="piste">
        <span class="barre" :style="{ width: largeur(part.montantHT) }"></span>
      </span>
      <span class="montant valeur">{{ formaterMontant(part.montantHT) }}</span>
      <span class="part">{{ Math.round(part.pourcentage) }} %</span>
    </li>
  </TransitionGroup>
  <p v-else class="discret">La répartition apparaîtra dès la première prestation ajoutée.</p>
</template>

<style scoped>
.repartition {
  position: relative;
  margin: 0;
  padding: 0;
  list-style: none;
}

.repartition li {
  display: grid;
  grid-template-columns: 6.5rem minmax(3rem, 1fr) 6.5rem 3rem;
  align-items: center;
  gap: 0.75rem;
  padding: 0.4rem 0;
}

.piste {
  display: block;
  height: 14px;
}

/* Une seule teinte : la longueur porte la grandeur, le libellé porte l'identité. */
.barre {
  display: block;
  height: 100%;
  min-width: 2px;
  border-radius: 0 4px 4px 0;
  background: var(--cypres);
  transition: width 600ms cubic-bezier(0.22, 1, 0.36, 1);
}

.valeur,
.part {
  text-align: right;
  white-space: nowrap;
  font-variant-numeric: tabular-nums;
}

.part {
  color: var(--ardoise);
}

/* Une catégorie qui apparaît, disparaît ou change de rang glisse à sa place. */
.part-move,
.part-enter-active,
.part-leave-active {
  transition: transform 450ms cubic-bezier(0.22, 1, 0.36, 1), opacity 300ms ease;
}

.part-enter-from,
.part-leave-to {
  opacity: 0;
}

.part-leave-active {
  position: absolute;
  width: 100%;
}

@media (prefers-reduced-motion: reduce) {
  .barre {
    transition: none;
  }
}
</style>
