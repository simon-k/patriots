<script setup lang="ts">
import { RouterView, useRouter } from 'vue-router'
import { useAuth } from '@/composables/useAuth'

const router = useRouter()
const { isAuthenticated, user, logout } = useAuth()

function handleLogout() {
  logout()
  router.push('/login')
}
</script>

<template>
  <div class="min-h-screen flex flex-col">
    <!-- Skip to main content link for accessibility -->
    <a href="#main-content" class="sr-only focus:not-sr-only focus:absolute focus:z-50 focus:p-4 focus:bg-patriots-red focus:text-white">
      Skip to main content
    </a>
    
    <!-- Header -->
    <header class="bg-patriots-navy shadow-md" role="banner">
      <nav class="container mx-auto px-4 py-4" aria-label="Main navigation">
        <div class="flex items-center justify-between">
          <!-- Logo / Title -->
          <router-link to="/" class="text-2xl font-bold text-white hover:text-patriots-silver transition-colors">
            Patriots Social 🏈
          </router-link>

          <!-- Navigation -->
          <div class="flex items-center gap-4">
            <router-link
              to="/"
              class="text-white hover:text-patriots-silver transition-colors font-medium"
            >
              Home
            </router-link>

            <template v-if="isAuthenticated">
              <router-link
                to="/profile"
                class="text-white hover:text-patriots-silver transition-colors font-medium"
              >
                Profile
              </router-link>
              <button
                @click="handleLogout"
                class="text-white hover:text-patriots-silver transition-colors font-medium"
              >
                Logout
              </button>
              <span class="text-patriots-silver text-sm">
                @{{ user?.username }}
              </span>
            </template>

            <template v-else>
              <router-link
                to="/login"
                class="text-white hover:text-patriots-silver transition-colors font-medium"
              >
                Login
              </router-link>
              <router-link
                to="/register"
                class="bg-patriots-red hover:bg-patriots-red/90 text-white px-4 py-2 rounded font-medium transition-colors"
              >
                Sign Up
              </router-link>
            </template>
          </div>
        </div>
      </nav>
    </header>

    <!-- Main Content -->
    <main id="main-content" class="flex-1 container mx-auto px-4 py-8" role="main">
      <RouterView />
    </main>

    <!-- Footer -->
    <footer class="bg-patriots-navy text-white py-6 mt-auto" role="contentinfo">
      <div class="container mx-auto px-4 text-center">
        <p class="text-patriots-silver">
          Patriots Social &copy; {{ new Date().getFullYear() }} | Go Pats! 🏈
        </p>
      </div>
    </footer>
  </div>
</template>
