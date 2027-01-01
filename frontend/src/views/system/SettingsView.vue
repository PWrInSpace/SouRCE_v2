<script setup lang="ts">
import { useLayoutStore } from '@/stores/layout'

const layoutStore = useLayoutStore()
</script>

<template>
  <section class="system-view">
    <h2>Settings</h2>

    <p v-if="layoutStore.error">Error: {{ layoutStore.error }}</p>
    <dl v-else-if="layoutStore.workspace">
      <dt>Workspace</dt>
      <dd>{{ layoutStore.workspace.title }}</dd>

      <dt>Schema version</dt>
      <dd>{{ layoutStore.workspace.version }}</dd>

      <dt>Views loaded</dt>
      <dd>{{ layoutStore.views.length }}</dd>
    </dl>
    <p v-else>No workspace loaded.</p>
  </section>
</template>
