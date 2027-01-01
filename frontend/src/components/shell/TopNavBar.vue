<script setup lang="ts">
import { useConnectionStore } from '@/stores/connection'
import { useLayoutStore } from '@/stores/layout'

const layoutStore = useLayoutStore()
const connectionStore = useConnectionStore()
</script>

<template>
  <header class="top-nav">
    <nav class="nav-group" aria-label="Mission views">
      <RouterLink
        v-for="view in layoutStore.views"
        :key="view.id"
        :to="{ name: 'mission', params: { viewId: view.id } }"
        class="nav-link"
      >
        {{ view.title }}
      </RouterLink>
    </nav>

    <div class="nav-group">
      <nav class="nav-group" aria-label="System views">
        <RouterLink :to="{ name: 'connection' }" class="nav-link">Connection</RouterLink>
        <RouterLink :to="{ name: 'diagnostics' }" class="nav-link">Diagnostics</RouterLink>
        <RouterLink :to="{ name: 'settings' }" class="nav-link">Settings</RouterLink>
      </nav>
      <span class="status-badge">{{ connectionStore.status }}</span>
    </div>
  </header>
</template>

<style scoped>
.top-nav {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
  padding: 0.5rem 1rem;
  background: var(--color-background-soft);
  border-bottom: 1px solid var(--color-border);
}

.nav-group {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.nav-link {
  padding: 0.35rem 0.7rem;
  color: var(--color-text);
  text-decoration: none;
  border: 1px solid transparent;
  border-radius: 4px;
}

.nav-link.router-link-active {
  border-color: var(--color-accent);
  color: var(--color-heading);
}

.status-badge {
  padding: 0.2rem 0.5rem;
  font-size: 0.85rem;
  border: 1px solid var(--color-border);
  border-radius: 4px;
}
</style>
