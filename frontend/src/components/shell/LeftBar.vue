<script setup lang="ts">
import { useLayoutStore } from '@/stores/layout'

const layoutStore = useLayoutStore()
</script>

<template>
  <aside v-if="layoutStore.leftBar" class="left-bar" aria-label="Left sidebar">
    <span>Left bar: {{ layoutStore.leftBar.id }} ({{ layoutStore.leftBar.type }})</span>
  </aside>
</template>

<style scoped>
.left-bar {
  min-width: 240px;
  flex-shrink: 0;
  padding: 0.75rem 1rem;
  background: var(--color-background-soft);
  border-right: 1px solid var(--color-border);
  font-size: 0.85rem;
  color: var(--color-text-muted);
}
</style>
