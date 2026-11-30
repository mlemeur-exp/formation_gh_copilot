<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { api } from '../api/client'
import RepartitionDevis from '../components/RepartitionDevis.vue'
import { useNombreAnime } from '../composables/useNombreAnime'
import type { DevisDetail, Prestation } from '../types'
import { formaterDate, formaterMontant, formaterTaux, libelleStatut } from '../utils/format'

const props = defineProps<{ id: number }>()

const devis = ref<DevisDetail | null>(null)
const prestations = ref<Prestation[]>([])
const erreur = ref<string | null>(null)
const codePrestation = ref('')
const quantite = ref(1)
const remise = ref(0)

const modifiable = computed(() => devis.value?.statut === 'Brouillon')
const enAttente = computed(() => devis.value?.statut === 'Envoye')

// Le total TTC défile jusqu'à sa nouvelle valeur à chaque modification du devis.
const totalTTCAnime = useNombreAnime(() => devis.value?.totaux.totalTTC ?? 0)

/** Les trois étapes de la vie d'un devis, avec leur état pour le devis affiché. */
const etapes = computed(() => {
  const statut = devis.value?.statut ?? 'Brouillon'
  const reponse = statut === 'Accepte' || statut === 'Refuse'
  return [
    { libelle: 'Brouillon', atteinte: true, courante: statut === 'Brouillon' },
    { libelle: 'Envoyé à la famille', atteinte: statut !== 'Brouillon', courante: statut === 'Envoye' },
    { libelle: reponse ? libelleStatut(statut) : 'Réponse de la famille', atteinte: reponse, courante: reponse },
  ]
})

/** Exécute un appel à l'API puis met à jour le devis affiché, ou affiche le message d'erreur. */
async function executer(action: () => Promise<DevisDetail>) {
  erreur.value = null
  try {
    devis.value = await action()
    remise.value = devis.value.remisePourcentage
  } catch (e) {
    erreur.value = e instanceof Error ? e.message : 'Une erreur inattendue est survenue.'
  }
}

async function ajouterLigne() {
  if (!codePrestation.value) return
  await executer(() => api.ajouterLigne(props.id, codePrestation.value, quantite.value))
  quantite.value = 1
}

onMounted(async () => {
  await executer(() => api.obtenirDevis(props.id))
  prestations.value = await api.listerPrestations().catch(() => [])
})
</script>

<template>
  <p class="fil"><RouterLink to="/">Devis</RouterLink> / {{ devis?.numero ?? '…' }}</p>
  <p v-if="erreur" class="message-erreur" role="alert">{{ erreur }}</p>

  <template v-if="devis">
    <div class="entete-page">
      <div>
        <h1>{{ devis.numero }}</h1>
        <p class="famille">
          Famille {{ devis.contact.nom }}
          <span v-if="devis.estExpire" class="badge expire">Expiré</span>
        </p>
      </div>
      <div class="actions">
        <button v-if="modifiable" class="bouton" @click="executer(() => api.envoyer(props.id))">Envoyer à la famille</button>
        <button v-if="enAttente" class="bouton" @click="executer(() => api.accepter(props.id))">Marquer accepté</button>
        <button v-if="enAttente" class="bouton secondaire" @click="executer(() => api.refuser(props.id))">Marquer refusé</button>
      </div>
    </div>

    <ol class="etapes" aria-label="Avancement du devis">
      <li
        v-for="etape in etapes"
        :key="etape.libelle"
        :class="{ atteinte: etape.atteinte, courante: etape.courante, refuse: etape.courante && devis.statut === 'Refuse' }"
        :aria-current="etape.courante ? 'step' : undefined"
      >
        {{ etape.libelle }}
      </li>
    </ol>

    <div class="mise-en-page">
      <article class="feuille entree">
        <section class="feuille-section parties">
          <div>
            <h2>Contact de la famille</h2>
            <p>{{ devis.contact.prenom }} {{ devis.contact.nom }}</p>
            <p class="discret">{{ devis.contact.email }}</p>
            <p class="discret">{{ devis.contact.telephone }}</p>
          </div>
          <div>
            <h2>Défunt</h2>
            <p>{{ devis.defunt.prenom }} {{ devis.defunt.nom }}</p>
            <p class="discret">{{ formaterDate(devis.defunt.dateNaissance) }} – {{ formaterDate(devis.defunt.dateDeces) }}</p>
          </div>
          <div>
            <h2>Validité</h2>
            <p>Créé le {{ formaterDate(devis.dateCreation) }}</p>
            <p class="discret">Valable jusqu'au {{ formaterDate(devis.dateValidite) }}</p>
          </div>
        </section>

        <section class="feuille-section">
          <h2 style="margin-bottom: 0.75rem">Prestations</h2>
          <div class="defilement">
            <table>
              <thead>
                <tr>
                  <th>Prestation</th>
                  <th class="nombre">Qté</th>
                  <th class="nombre">Prix unitaire HT</th>
                  <th class="nombre">TVA</th>
                  <th class="nombre">Montant HT</th>
                  <th v-if="modifiable"><span class="masque">Action</span></th>
                </tr>
              </thead>
              <TransitionGroup tag="tbody" name="ligne">
                <tr v-for="ligne in devis.lignes" :key="ligne.id">
                  <td>
                    {{ ligne.libelle }}
                    <span v-if="!ligne.remisable" class="non-remisable">non remisable</span>
                  </td>
                  <td class="nombre">{{ ligne.quantite }}</td>
                  <td class="nombre discret">{{ formaterMontant(ligne.prixUnitaireHT) }}</td>
                  <td class="nombre discret">{{ formaterTaux(ligne.tauxTva) }}</td>
                  <td class="nombre montant">{{ formaterMontant(ligne.montantHT) }}</td>
                  <td v-if="modifiable" class="nombre">
                    <button class="bouton discret" @click="executer(() => api.supprimerLigne(props.id, ligne.id))">Retirer</button>
                  </td>
                </tr>
                <tr v-if="devis.lignes.length === 0" key="vide">
                  <td colspan="6" class="discret">Ce devis ne contient encore aucune prestation. Ajoutez-en une ci-dessous.</td>
                </tr>
              </TransitionGroup>
            </table>
          </div>
        </section>

        <section class="feuille-section">
          <h2 style="margin-bottom: 0.75rem">Répartition par catégorie</h2>
          <RepartitionDevis :lignes="devis.lignes" />
        </section>

        <section v-if="modifiable" class="feuille-section ajout">
          <form class="actions" @submit.prevent="ajouterLigne">
            <div style="flex: 1; min-width: 240px">
              <label for="prestation">Ajouter une prestation</label>
              <select id="prestation" v-model="codePrestation">
                <option value="" disabled>Choisir dans le catalogue…</option>
                <option v-for="prestation in prestations" :key="prestation.code" :value="prestation.code">
                  {{ prestation.libelle }} – {{ formaterMontant(prestation.prixUnitaireHT) }} HT
                </option>
              </select>
            </div>
            <div style="width: 90px">
              <label for="quantite">Quantité</label>
              <input id="quantite" v-model.number="quantite" type="number" min="1" />
            </div>
            <button class="bouton" type="submit" :disabled="!codePrestation">Ajouter</button>
          </form>
        </section>
      </article>

      <aside class="totaux entree entree-tardive" aria-label="Totaux du devis">
        <p class="totaux-titre">Total TTC</p>
        <p class="totaux-ttc montant" aria-hidden="true">{{ formaterMontant(totalTTCAnime) }}</p>
        <p class="masque" aria-live="polite">Total TTC : {{ formaterMontant(devis.totaux.totalTTC) }}</p>

        <dl class="decompte">
          <div>
            <dt>Total brut HT</dt>
            <dd>{{ formaterMontant(devis.totaux.totalBrutHT) }}</dd>
          </div>
          <div>
            <dt>Remise commerciale ({{ formaterTaux(devis.remisePourcentage) }})</dt>
            <dd>− {{ formaterMontant(devis.totaux.totalRemise) }}</dd>
          </div>
          <div class="sous-total">
            <dt>Total net HT</dt>
            <dd>{{ formaterMontant(devis.totaux.totalNetHT) }}</dd>
          </div>
          <div v-for="tva in devis.totaux.tva" :key="tva.taux">
            <dt>TVA {{ formaterTaux(tva.taux) }} sur {{ formaterMontant(tva.baseHT) }}</dt>
            <dd>{{ formaterMontant(tva.montant) }}</dd>
          </div>
        </dl>

        <form v-if="modifiable" class="remise" @submit.prevent="executer(() => api.modifierRemise(props.id, remise))">
          <div>
            <label for="remise">Remise (%)</label>
            <input id="remise" v-model.number="remise" type="number" min="0" max="15" />
          </div>
          <button class="bouton" type="submit">Appliquer</button>
        </form>
      </aside>
    </div>
  </template>
</template>

<style scoped>
.famille {
  display: flex;
  align-items: center;
  gap: 0.6rem;
  margin-top: 0.35rem;
  font-size: 1.1rem;
  color: var(--ardoise);
}

/* Avancement : une suite de trois étapes reliées par un trait. */
.etapes {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem 0;
  margin: 0 0 1.75rem;
  padding: 0;
  list-style: none;
  font-size: 0.95rem;
  color: var(--ardoise);
}

.etapes li {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.etapes li::before {
  content: '';
  width: 0.7rem;
  height: 0.7rem;
  border: 2px solid var(--pierre-fonce);
  border-radius: 50%;
  background: var(--pierre);
}

.etapes li + li {
  margin-left: 0.75rem;
}

.etapes li:not(:last-child)::after {
  content: '';
  width: 2.5rem;
  height: 2px;
  margin-left: 0.25rem;
  background: var(--pierre-fonce);
}

.etapes li.atteinte {
  color: var(--encre);
}

.etapes li.atteinte::before {
  border-color: var(--cypres);
  background: var(--cypres);
}

.etapes li.courante {
  font-weight: 600;
}

.etapes li.refuse::before {
  border-color: var(--brique);
  background: var(--brique);
}

.mise-en-page {
  display: grid;
  grid-template-columns: minmax(0, 1fr) 21rem;
  gap: 1.5rem;
  align-items: start;
}

.parties {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(190px, 1fr));
  gap: 1.5rem;
}

.parties h2 {
  font-family: var(--police-texte);
  font-size: 0.9rem;
  font-weight: 500;
  color: var(--ardoise);
  margin-bottom: 0.35rem;
}

.parties p:first-of-type {
  font-family: var(--police-titre);
  font-size: 1.15rem;
}

.defilement {
  position: relative;
  overflow-x: auto;
}

.defilement table {
  min-width: 34rem;
}

.non-remisable {
  margin-left: 0.4rem;
  padding: 0.05rem 0.4rem;
  border: 1px solid var(--pierre-fonce);
  border-radius: var(--rayon);
  font-size: 0.8rem;
  color: var(--ardoise);
  white-space: nowrap;
}

.ajout {
  background: #f7f9f8;
  border-radius: 0 0 var(--rayon) var(--rayon);
}

/* À l'ouverture, la feuille puis le panneau des totaux se posent sur la page. */
.entree {
  animation: se-poser 500ms cubic-bezier(0.22, 1, 0.36, 1) backwards;
}

.entree-tardive {
  animation-delay: 120ms;
}

@keyframes se-poser {
  from {
    opacity: 0;
    transform: translateY(14px);
  }
}

/* Une prestation ajoutée s'allume brièvement, une prestation retirée s'efface. */
.ligne-enter-active {
  animation: surligner 1400ms ease-out;
}

.ligne-leave-active {
  transition: opacity 200ms ease;
}

.ligne-leave-to {
  opacity: 0;
}

@keyframes surligner {
  from {
    background: var(--cypres-clair);
  }
}

@media (prefers-reduced-motion: reduce) {
  .entree,
  .ligne-enter-active {
    animation: none;
  }
}

.masque {
  position: absolute;
  width: 1px;
  height: 1px;
  overflow: hidden;
  clip-path: inset(50%);
}

/* Totaux : le panneau sombre, seul élément fort de la page. */
.totaux {
  position: sticky;
  top: 1.5rem;
  padding: 1.75rem;
  border-radius: var(--rayon);
  background: var(--cypres);
  color: #fff;
}

.totaux-titre {
  color: var(--cypres-clair);
}

.totaux-ttc {
  font-size: 2.6rem;
  font-weight: 600;
  line-height: 1.1;
  letter-spacing: -0.01em;
  margin-bottom: 1.5rem;
}

.decompte {
  margin: 0;
  font-size: 0.95rem;
}

.decompte div {
  display: flex;
  justify-content: space-between;
  gap: 1rem;
  padding: 0.5rem 0;
  border-top: 1px solid rgb(255 255 255 / 0.16);
}

.decompte dt {
  color: var(--cypres-clair);
}

.decompte dd {
  margin: 0;
  white-space: nowrap;
  font-variant-numeric: tabular-nums;
}

.decompte .sous-total dt,
.decompte .sous-total dd {
  color: #fff;
  font-weight: 600;
}

.remise {
  display: flex;
  align-items: end;
  gap: 0.6rem;
  margin-top: 1.5rem;
  padding-top: 1.25rem;
  border-top: 1px solid rgb(255 255 255 / 0.16);
}

.remise div {
  width: 6rem;
}

.remise label {
  color: var(--cypres-clair);
}

.remise input {
  border-color: transparent;
}

.remise .bouton {
  flex: 1;
  background: #fff;
  border-color: #fff;
  color: var(--cypres);
}

.remise .bouton:hover {
  background: var(--cypres-clair);
}

.totaux :focus-visible {
  outline-color: #fff;
}

@media (max-width: 900px) {
  .mise-en-page {
    grid-template-columns: minmax(0, 1fr);
  }

  .totaux {
    position: static;
  }
}

@media (max-width: 640px) {
  .etapes {
    flex-direction: column;
  }

  .etapes li + li {
    margin-left: 0;
  }

  .etapes li:not(:last-child)::after {
    display: none;
  }
}
</style>
