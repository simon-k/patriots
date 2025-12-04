import { storeToRefs } from 'pinia'
import { useAuthStore } from '@/stores/auth'

/**
 * Composable for managing authentication state and operations
 * Provides reactive access to current user and authentication status
 * 
 * @returns Object containing:
 *   - user: Reactive reference to current authenticated user (null if not logged in)
 *   - isAuthenticated: Reactive boolean indicating if user is logged in
 *   - login: Function to set authentication state with user and token
 *   - logout: Function to clear authentication state
 *   - updateUser: Function to update current user information
 * 
 * @example
 * const { user, isAuthenticated, login, logout } = useAuth()
 * if (isAuthenticated.value) {
 *   console.log('Welcome', user.value.username)
 * }
 */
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
