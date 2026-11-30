<script setup lang="ts">
import { reactive, ref } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import { api } from '../api/client'
import type { CreationDevis } from '../types'

const router = useRouter()
const erreur = ref<string | null>(null)
const envoiEnCours = ref(false)

const formulaire = reactive<CreationDevis>({
  contact: { nom: '', prenom: '', email: '', telephone: '' },
  defunt: { nom: '', prenom: '', dateNaissance: '', dateDeces: '' },
  remisePourcentage: 0,
})

async function creer() {
  erreur.value = null
  envoiEnCours.value = true
  try {
    const devis = await api.creerDevis(formulaire)
    await router.push({ name: 'detail', params: { id: devis.id } })
  } catch (e) {
    erreur.value = e instanceof Error ? e.message : 'Une erreur inattendue est survenue.'
  } finally {
    envoiEnCours.value = false
  }
}
</script>

<template>
  <p class="fil"><RouterLink to="/">Devis</RouterLink> / Nouveau devis</p>
  <div class="entete-page">
    <h1>Nouveau devis</h1>
  </div>
  <p v-if="erreur" class="message-erreur" role="alert">{{ erreur }}</p>

  <form class="feuille formulaire" @submit.prevent="creer">
    <section class="feuille-section">
      <h2>Contact de la famille</h2>
      <p class="discret aide">La personne à qui le devis sera envoyé.</p>
      <div class="grille">
        <div>
          <label for="contact-nom">Nom</label>
          <input id="contact-nom" v-model="formulaire.contact.nom" required autocomplete="off" />
        </div>
        <div>
          <label for="contact-prenom">Prénom</label>
          <input id="contact-prenom" v-model="formulaire.contact.prenom" required autocomplete="off" />
        </div>
        <div>
          <label for="contact-email">E-mail</label>
          <input id="contact-email" v-model="formulaire.contact.email" type="email" required autocomplete="off" />
        </div>
        <div>
          <label for="contact-telephone">Téléphone (facultatif)</label>
          <input id="contact-telephone" v-model="formulaire.contact.telephone" type="tel" autocomplete="off" />
        </div>
      </div>
    </section>

    <section class="feuille-section">
      <h2>Défunt</h2>
      <div class="grille" style="margin-top: 1rem">
        <div>
          <label for="defunt-nom">Nom</label>
          <input id="defunt-nom" v-model="formulaire.defunt.nom" required autocomplete="off" />
        </div>
        <div>
          <label for="defunt-prenom">Prénom</label>
          <input id="defunt-prenom" v-model="formulaire.defunt.prenom" required autocomplete="off" />
        </div>
        <div>
          <label for="defunt-naissance">Date de naissance</label>
          <input id="defunt-naissance" v-model="formulaire.defunt.dateNaissance" type="date" required />
        </div>
        <div>
          <label for="defunt-deces">Date de décès</label>
          <input id="defunt-deces" v-model="formulaire.defunt.dateDeces" type="date" required />
        </div>
      </div>
    </section>

    <section class="feuille-section">
      <h2>Conditions</h2>
      <p class="discret aide">La remise va de 0 à 15 %. Les prestations s'ajoutent à l'étape suivante.</p>
      <div style="max-width: 220px">
        <label for="remise">Remise commerciale (%)</label>
        <input id="remise" v-model.number="formulaire.remisePourcentage" type="number" min="0" max="15" />
      </div>
    </section>

    <section class="feuille-section actions pied">
      <button class="bouton" type="submit" :disabled="envoiEnCours">Créer le devis</button>
      <RouterLink to="/" class="bouton secondaire">Annuler</RouterLink>
    </section>
  </form>
</template>

<style scoped>
.formulaire {
  max-width: 46rem;
}

.aide {
  margin: 0.25rem 0 1rem;
}

.pied {
  background: #f7f9f8;
  border-radius: 0 0 var(--rayon) var(--rayon);
}
</style>
