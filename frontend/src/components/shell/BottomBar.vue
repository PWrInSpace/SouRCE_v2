<script setup lang="ts">
import { useLayoutStore } from '@/stores/layout'

const layoutStore = useLayoutStore()
</script>

<template>
  <footer v-if="layoutStore.bottomBar" class="global-bar">
    <span>Bottom bar: {{ layoutStore.bottomBar.id }} ({{ layoutStore.bottomBar.type }})</span>
  </footer>
</template>

<style scoped>
.global-bar {
  padding: 0.5rem 1rem;
  background: var(--color-background-soft);
  border-top: 1px solid var(--color-border);
  font-size: 0.85rem;
  color: var(--color-text-muted);
}
</style>
