import { createRouter, createWebHistory } from 'vue-router'
import DetailDevis from './views/DetailDevis.vue'
import ListeDevis from './views/ListeDevis.vue'
import NouveauDevis from './views/NouveauDevis.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'liste', component: ListeDevis },
    { path: '/devis/nouveau', name: 'nouveau', component: NouveauDevis },
    { path: '/devis/:id(\\d+)', name: 'detail', component: DetailDevis, props: (route) => ({ id: Number(route.params.id) }) },
  ],
})
