<script setup lang="ts">
import { onMounted, onUnmounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { MockSensorSource } from '@/services/mockSensorSource'
import type { SensorSource } from '@/services/sensorSource'
import { useConnectionStore } from '@/stores/connection'
import { useLayoutStore } from '@/stores/layout'
import { useSensorsStore } from '@/stores/sensors'
import TopNavBar from '@/components/shell/TopNavBar.vue'
import BottomBar from '@/components/shell/BottomBar.vue'
import LeftBar from '@/components/shell/LeftBar.vue'
import RightBar from '@/components/shell/RightBar.vue'

const route = useRoute()
const router = useRouter()
const layoutStore = useLayoutStore()
const sensorsStore = useSensorsStore()
const connectionStore = useConnectionStore()

const source: SensorSource = new MockSensorSource()

onMounted(async () => {
  connectionStore.setSourceName(source.name)

  await layoutStore.loadWorkspace(() => source.loadWorkspace())

  if (route.name === 'home' && layoutStore.defaultViewId) {
    await router.replace({ name: 'mission', params: { viewId: layoutStore.defaultViewId } })
  }

  await source.connect({
    onSnapshot: (snapshot) => sensorsStore.applySnapshot(snapshot),
    onStatusChange: (status, error) => connectionStore.setStatus(status, error),
    onLayoutUpdated: (workspace) => layoutStore.setWorkspace(workspace),
  })
})

onUnmounted(() => {
  void source.disconnect()
})
</script>

<template>
  <div class="app-shell">
    <TopNavBar />
    <div class="app-body">
      <LeftBar />
      <main class="app-main">
        <RouterView />
      </main>
      <RightBar />
    </div>
    <BottomBar />
  </div>
</template>

<style scoped>
.app-shell {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
}

.app-body {
  display: flex;
  flex: 1;
}

.app-main {
  flex: 1;
  padding: 1rem;
}
</style>
