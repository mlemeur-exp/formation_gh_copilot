<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router'
</script>

<template>
  <header class="bandeau">
    <div class="bandeau-contenu">
      <RouterLink to="/" class="marque">
        <svg class="rameau" viewBox="0 0 24 24" aria-hidden="true">
          <path d="M12 22V9" />
          <path d="M12 9c0-3.5-2-6-5-7 0 4 1.5 6.5 5 7Z" />
          <path d="M12 9c0-3.5 2-6 5-7 0 4-1.5 6.5-5 7Z" />
          <path d="M12 15c-1-2.5-3-4-6-4 .5 3 2.5 4.5 6 4Z" />
          <path d="M12 15c1-2.5 3-4 6-4-.5 3-2.5 4.5-6 4Z" />
        </svg>
        Devis d'obsèques
      </RouterLink>
      <span class="mention">Application de formation, données fictives</span>
    </div>
  </header>
  <main class="contenu">
    <RouterView />
  </main>
</template>

<style scoped>
.bandeau {
  background: var(--cypres);
  color: #fff;
}

.bandeau-contenu {
  display: flex;
  flex-wrap: wrap;
  justify-content: space-between;
  align-items: center;
  gap: 0.5rem 1rem;
  max-width: 1180px;
  margin: 0 auto;
  padding: 0.9rem 1.5rem;
}

.marque {
  display: inline-flex;
  align-items: center;
  gap: 0.6rem;
  color: #fff;
  font-family: var(--police-titre);
  font-size: 1.2rem;
  font-weight: 600;
  text-decoration: none;
}

.rameau {
  width: 1.5rem;
  height: 1.5rem;
  fill: none;
  stroke: currentColor;
  stroke-width: 1.4;
  stroke-linecap: round;
  stroke-linejoin: round;
}

.mention {
  font-size: 0.9rem;
  color: var(--cypres-clair);
}

.contenu {
  max-width: 1180px;
  margin: 0 auto;
  padding: 2.5rem 1.5rem 4rem;
}
</style>
