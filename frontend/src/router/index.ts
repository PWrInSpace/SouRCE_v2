import { createRouter, createWebHistory } from 'vue-router'
import DynamicMissionView from '@/views/DynamicMissionView.vue'
import ConnectionView from '@/views/system/ConnectionView.vue'
import DiagnosticsView from '@/views/system/DiagnosticsView.vue'
import SettingsView from '@/views/system/SettingsView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: DynamicMissionView,
    },
    {
      path: '/mission/:viewId',
      name: 'mission',
      component: DynamicMissionView,
    },
    {
      path: '/connection',
      name: 'connection',
      component: ConnectionView,
    },
    {
      path: '/diagnostics',
      name: 'diagnostics',
      component: DiagnosticsView,
    },
    {
      path: '/settings',
      name: 'settings',
      component: SettingsView,
    },
  ],
})

export default router
