import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import type { User } from '@/types/user'
import { authService } from '@/services/authService'

export const useAuthStore = defineStore('auth', () => {
  const token = ref<string | null>(localStorage.getItem('auth_token'))
  const user = ref<User | null>(
    localStorage.getItem('auth_user') ? JSON.parse(localStorage.getItem('auth_user')!) : null
  )

  const isAuthenticated = computed(() => !!token.value)

  function setAuth(newToken: string, newUser: User) {
    console.log('[AuthStore] setAuth called with token:', newToken.substring(0, 20) + '...', 'user:', newUser.username)
    token.value = newToken
    user.value = newUser
    localStorage.setItem('auth_token', newToken)
    localStorage.setItem('auth_user', JSON.stringify(newUser))
    console.log('[AuthStore] Token stored in localStorage')
  }

  function clearAuth() {
    token.value = null
    user.value = null
    localStorage.removeItem('auth_token')
    localStorage.removeItem('auth_user')
  }

  function updateUser(updatedUser: User) {
    user.value = updatedUser
    localStorage.setItem('auth_user', JSON.stringify(updatedUser))
  }

  async function login(email: string, password: string) {
    const response = await authService.login({ email, password })
    setAuth(response.token, response.user)
    return response
  }

  async function register(email: string, username: string, password: string) {
    const response = await authService.register({ email, username, password })
    setAuth(response.token, response.user)
    return response
  }

  function logout() {
    authService.logout()
    clearAuth()
  }

  return {
    token,
    user,
    isAuthenticated,
    setAuth,
    clearAuth,
    updateUser,
    login,
    register,
    logout,
  }
})
