<script setup lang="ts">
import { computed } from 'vue'
import { useConnectionStore } from '@/stores/connection'
import { useSensorsStore } from '@/stores/sensors'

const connectionStore = useConnectionStore()
const sensorsStore = useSensorsStore()

const formattedLastUpdate = computed(() =>
  sensorsStore.lastUpdatedAt === null
    ? '—'
    : new Date(sensorsStore.lastUpdatedAt).toLocaleTimeString(),
)
</script>

<template>
  <section class="system-view">
    <h2>Connection</h2>

    <dl>
      <dt>Status</dt>
      <dd>{{ connectionStore.status }}</dd>

      <dt>Source</dt>
      <dd>{{ connectionStore.activeSourceName ?? '—' }}</dd>

      <dt>Last error</dt>
      <dd>{{ connectionStore.lastError ?? 'None' }}</dd>

      <dt>Sensors received</dt>
      <dd>{{ sensorsStore.sensorCount }}</dd>

      <dt>Last packet</dt>
      <dd>{{ formattedLastUpdate }}</dd>
    </dl>
  </section>
</template>
