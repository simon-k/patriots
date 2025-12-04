<template>
  <form @submit.prevent="handleSubmit" class="space-y-4">
    <h2 class="text-2xl font-bold text-patriots-navy mb-6">Login</h2>
    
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
      placeholder="Enter your password"
      :error="errors.password"
      required
    />
    
    <div v-if="errors.general" class="text-patriots-red text-sm">
      {{ errors.general }}
    </div>
    
    <div class="flex items-center justify-between mb-2">
      <router-link 
        to="/reset-password" 
        class="text-sm text-patriots-navy hover:text-patriots-red transition-colors"
      >
        Forgot password?
      </router-link>
    </div>
    
    <AppButton
      type="submit"
      :disabled="isLoading"
      class="w-full"
    >
      {{ isLoading ? 'Logging in...' : 'Login' }}
    </AppButton>
    
    <p class="text-center text-sm text-patriots-silver">
      Don't have an account?
      <router-link to="/register" class="text-patriots-red hover:underline">
        Register here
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
  email: '',
  password: '',
})

const errors = reactive({
  email: '',
  password: '',
  general: '',
})

function validateForm(): boolean {
  errors.email = ''
  errors.password = ''
  errors.general = ''
  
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
  
  return true
}

async function handleSubmit() {
  if (!validateForm()) return
  
  isLoading.value = true
  errors.general = ''
  
  try {
    await authStore.login(formData.email, formData.password)
    router.push('/')
  } catch (error: any) {
    errors.general = error.response?.data?.message || 'Login failed. Please try again.'
  } finally {
    isLoading.value = false
  }
}
</script>
