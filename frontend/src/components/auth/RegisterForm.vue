<template>
  <form @submit.prevent="handleSubmit" class="space-y-4">
    <h2 class="text-2xl font-bold text-patriots-navy mb-6">Register</h2>
    
    <AppInput
      v-model="formData.username"
      type="text"
      label="Username"
      placeholder="Choose a username (3-20 characters)"
      :error="errors.username"
      required
    />
    
    <AppInput
      v-model="formData.email"
      type="email"
      label="Email"
      placeholder="your@email.com"
      :error="errors.email"
      required
    />
    
    <AppInput
      v-model="formData.password"
      type="password"
      label="Password"
      placeholder="Choose a password (min 8 characters)"
      :error="errors.password"
      required
    />
    
    <div v-if="errors.general" class="text-patriots-red text-sm">
      {{ errors.general }}
    </div>
    
    <AppButton
      type="submit"
      :disabled="isLoading"
      class="w-full"
    >
      {{ isLoading ? 'Creating account...' : 'Register' }}
    </AppButton>
    
    <p class="text-center text-sm text-patriots-silver">
      Already have an account?
      <router-link to="/login" class="text-patriots-red hover:underline">
        Login here
      </router-link>
    </p>
  </form>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import AppInput from '@/components/common/AppInput.vue'
import AppButton from '@/components/common/AppButton.vue'

const router = useRouter()
const authStore = useAuthStore()

const isLoading = ref(false)
const formData = reactive({
  username: '',
  email: '',
  password: '',
})

const errors = reactive({
  username: '',
  email: '',
  password: '',
  general: '',
})

function validateForm(): boolean {
  errors.username = ''
  errors.email = ''
  errors.password = ''
  errors.general = ''
  
  if (!formData.username) {
    errors.username = 'Username is required'
    return false
  }
  
  if (formData.username.length < 3 || formData.username.length > 20) {
    errors.username = 'Username must be 3-20 characters'
    return false
  }
  
  if (!/^[a-zA-Z0-9_]+$/.test(formData.username)) {
    errors.username = 'Username can only contain letters, numbers, and underscores'
    return false
  }
  
  if (!formData.email) {
    errors.email = 'Email is required'
    return false
  }
  
  if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.email)) {
    errors.email = 'Invalid email format'
    return false
  }
  
  if (!formData.password) {
    errors.password = 'Password is required'
    return false
  }
  
  if (formData.password.length < 8) {
    errors.password = 'Password must be at least 8 characters'
    return false
  }
  
  return true
}

async function handleSubmit() {
  if (!validateForm()) return
  
  isLoading.value = true
  errors.general = ''
  
  try {
    await authStore.register(formData.email, formData.username, formData.password)
    router.push('/profile')
  } catch (error: any) {
    errors.general = error.response?.data?.message || 'Registration failed. Please try again.'
  } finally {
    isLoading.value = false
  }
}
</script>
