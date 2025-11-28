<template>
  <div class="password-reset-container max-w-md mx-auto p-6">
    <div v-if="step === 'request'" class="bg-white rounded-lg shadow-md p-8">
      <h2 class="text-2xl font-bold text-patriots-navy mb-6">Reset Your Password</h2>
      
      <form @submit.prevent="requestReset">
        <div class="mb-4">
          <label for="email" class="block text-sm font-medium text-patriots-navy mb-2">
            Email Address
          </label>
          <input
            id="email"
            v-model="email"
            type="email"
            required
            class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-patriots-red"
            placeholder="Enter your email"
          />
        </div>

        <button
          type="submit"
          :disabled="isSubmitting"
          class="w-full bg-patriots-red text-white font-semibold py-3 px-6 rounded-lg hover:bg-red-700 transition-colors disabled:bg-gray-400"
        >
          {{ isSubmitting ? 'Sending...' : 'Send Reset Link' }}
        </button>

        <p v-if="message" class="mt-4 text-center text-sm" :class="messageClass">
          {{ message }}
        </p>
      </form>

      <div class="mt-6 text-center">
        <router-link to="/login" class="text-patriots-navy hover:text-patriots-red text-sm">
          Back to Login
        </router-link>
      </div>
    </div>

    <div v-else-if="step === 'reset'" class="bg-white rounded-lg shadow-md p-8">
      <h2 class="text-2xl font-bold text-patriots-navy mb-6">Enter New Password</h2>
      
      <form @submit.prevent="resetPassword">
        <div class="mb-4">
          <label for="new-password" class="block text-sm font-medium text-patriots-navy mb-2">
            New Password
          </label>
          <input
            id="new-password"
            v-model="newPassword"
            type="password"
            required
            minlength="8"
            class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-patriots-red"
            placeholder="Enter new password (min 8 characters)"
          />
        </div>

        <div class="mb-6">
          <label for="confirm-password" class="block text-sm font-medium text-patriots-navy mb-2">
            Confirm Password
          </label>
          <input
            id="confirm-password"
            v-model="confirmPassword"
            type="password"
            required
            minlength="8"
            class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-patriots-red"
            placeholder="Confirm new password"
          />
          <p v-if="passwordMismatch" class="mt-1 text-sm text-red-600">
            Passwords do not match
          </p>
        </div>

        <button
          type="submit"
          :disabled="isSubmitting || passwordMismatch"
          class="w-full bg-patriots-red text-white font-semibold py-3 px-6 rounded-lg hover:bg-red-700 transition-colors disabled:bg-gray-400"
        >
          {{ isSubmitting ? 'Resetting...' : 'Reset Password' }}
        </button>

        <p v-if="message" class="mt-4 text-center text-sm" :class="messageClass">
          {{ message }}
        </p>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { authService } from '@/services/authService'

const router = useRouter()
const route = useRoute()

const step = ref<'request' | 'reset'>('request')
const email = ref('')
const newPassword = ref('')
const confirmPassword = ref('')
const isSubmitting = ref(false)
const message = ref('')
const messageClass = ref('')

// Check if we have a token in the URL (coming from email link)
const resetToken = route.query.token as string
if (resetToken) {
  step.value = 'reset'
  email.value = route.query.email as string || ''
}

const passwordMismatch = computed(() => {
  return !!(newPassword.value && confirmPassword.value && newPassword.value !== confirmPassword.value)
})

async function requestReset() {
  isSubmitting.value = true
  message.value = ''
  
  try {
    await authService.forgotPassword(email.value)
    message.value = 'If an account exists with this email, a password reset link has been sent.'
    messageClass.value = 'text-green-600'
  } catch (error) {
    message.value = 'An error occurred. Please try again.'
    messageClass.value = 'text-red-600'
  } finally {
    isSubmitting.value = false
  }
}

async function resetPassword() {
  if (passwordMismatch.value) return
  
  isSubmitting.value = true
  message.value = ''
  
  try {
    await authService.resetPassword(email.value, resetToken, newPassword.value)
    message.value = 'Password reset successfully! Redirecting to login...'
    messageClass.value = 'text-green-600'
    
    setTimeout(() => {
      router.push('/login')
    }, 2000)
  } catch (error) {
    message.value = 'Invalid or expired reset token. Please request a new one.'
    messageClass.value = 'text-red-600'
  } finally {
    isSubmitting.value = false
  }
}
</script>
