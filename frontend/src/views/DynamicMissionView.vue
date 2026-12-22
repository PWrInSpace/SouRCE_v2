<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { useLayoutStore } from '@/stores/layout'

const route = useRoute()
const layoutStore = useLayoutStore()

const viewId = computed(() => {
  const param = route.params.viewId
  return Array.isArray(param) ? (param[0] ?? '') : (param ?? '')
})

const currentView = computed(() => layoutStore.getViewById(viewId.value))
</script>

<template>
  <section class="mission-view">
    <p v-if="layoutStore.error">Error: {{ layoutStore.error }}</p>
    <p v-else-if="!layoutStore.workspace">Loading workspace…</p>
    <p v-else-if="!currentView">View "{{ viewId }}" not found.</p>

    <template v-else>
      <h2>{{ currentView.title }}</h2>
      <pre>{{ JSON.stringify(currentView.root, null, 2) }}</pre>
    </template>
  </section>
</template>
