<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { api } from '../api/client'
import type { DevisResume } from '../types'
import { formaterDate, formaterMontant, libelleStatut } from '../utils/format'

const devis = ref<DevisResume[]>([])
const chargement = ref(true)
const erreur = ref<string | null>(null)

onMounted(async () => {
  try {
    devis.value = await api.listerDevis()
  } catch (e) {
    erreur.value = e instanceof Error ? e.message : 'Impossible de charger les devis.'
  } finally {
    chargement.value = false
  }
})
</script>

<template>
  <div class="entete-page">
    <h1>Devis</h1>
    <RouterLink to="/devis/nouveau" class="bouton">Créer un devis</RouterLink>
  </div>

  <p v-if="erreur" class="message-erreur">{{ erreur }}</p>
  <p v-else-if="chargement" class="discret">Chargement des devis…</p>

  <div v-else class="feuille feuille-section">
    <table>
      <thead>
        <tr>
          <th>Numéro</th>
          <th>Famille</th>
          <th>Créé le</th>
          <th>Valable jusqu'au</th>
          <th>Statut</th>
          <th class="nombre">Total TTC</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="ligne in devis" :key="ligne.id" class="ligne-devis">
          <td>
            <RouterLink :to="{ name: 'detail', params: { id: ligne.id } }" class="numero">{{ ligne.numero }}</RouterLink>
          </td>
          <td class="famille">{{ ligne.nomFamille }}</td>
          <td class="discret">{{ formaterDate(ligne.dateCreation) }}</td>
          <td>
            <span :class="{ discret: !ligne.estExpire }">{{ formaterDate(ligne.dateValidite) }}</span>
            <span v-if="ligne.estExpire" class="badge expire" style="margin-left: 0.5rem">Expiré</span>
          </td>
          <td>
            <span class="badge" :class="ligne.statut.toLowerCase()">{{ libelleStatut(ligne.statut) }}</span>
          </td>
          <td class="nombre montant total">{{ formaterMontant(ligne.totalTTC) }}</td>
        </tr>
        <tr v-if="devis.length === 0">
          <td colspan="6" class="discret">Aucun devis pour le moment. Créez le premier avec le bouton « Créer un devis ».</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.feuille {
  overflow-x: auto;
}

.feuille table {
  min-width: 44rem;
}

.ligne-devis td {
  padding-top: 1rem;
  padding-bottom: 1rem;
}

.numero {
  font-weight: 600;
  font-variant-numeric: tabular-nums;
  text-decoration: none;
}

.numero:hover {
  text-decoration: underline;
}

.famille {
  font-family: var(--police-titre);
  font-size: 1.1rem;
}

.total {
  font-size: 1.1rem;
  font-weight: 600;
}
</style>
