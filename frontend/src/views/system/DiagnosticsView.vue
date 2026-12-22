<script setup lang="ts">
import { computed } from 'vue'
import { useSensorsStore } from '@/stores/sensors'

const sensorsStore = useSensorsStore()

const sensorEntries = computed(() =>
  Object.entries(sensorsStore.snapshot).sort(([a], [b]) => a.localeCompare(b)),
)
</script>

<template>
  <section class="system-view">
    <h2>Diagnostics</h2>

    <p v-if="sensorEntries.length === 0">No sensor data received yet.</p>

    <table v-else>
      <thead>
        <tr>
          <th>Sensor</th>
          <th>Value</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="[sensorId, value] in sensorEntries" :key="sensorId">
          <td>{{ sensorId }}</td>
          <td>{{ value }}</td>
        </tr>
      </tbody>
    </table>
  </section>
</template>
