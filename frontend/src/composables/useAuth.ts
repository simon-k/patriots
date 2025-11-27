import { storeToRefs } from 'pinia'
import { useAuthStore } from '@/stores/auth'

export function useAuth() {
  const authStore = useAuthStore()
  const { user, isAuthenticated } = storeToRefs(authStore)

  return {
    user,
    isAuthenticated,
    login: authStore.setAuth,
    logout: authStore.clearAuth,
    updateUser: authStore.updateUser,
  }
}
