<template>
  <form @submit.prevent="handleSubmit" class="space-y-4">
    <h3 class="text-xl font-bold text-patriots-navy mb-4">Edit Profile</h3>
    
    <AppInput
      v-model="formData.username"
      type="text"
      label="Username"
      placeholder="Your username (3-20 characters)"
      :error="errors.username"
    />
    
    <div class="space-y-2">
      <label class="block text-sm font-medium text-gray-700">
        Bio
      </label>
      <textarea
        v-model="formData.bio"
        rows="4"
        maxlength="500"
        class="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-patriots-red"
        :class="{ 'border-patriots-red': errors.bio }"
        placeholder="Tell us about yourself (max 500 characters)"
      />
      <div class="flex justify-between text-xs">
        <span v-if="errors.bio" class="text-patriots-red">{{ errors.bio }}</span>
        <span class="text-patriots-silver ml-auto">
          {{ formData.bio?.length || 0 }}/500
        </span>
      </div>
    </div>
    
    <div v-if="errors.general" class="text-patriots-red text-sm">
      {{ errors.general }}
    </div>
    
    <div v-if="successMessage" class="text-green-600 text-sm">
      {{ successMessage }}
    </div>
    
    <div class="flex gap-3">
      <AppButton
        type="submit"
        :disabled="isLoading"
      >
        {{ isLoading ? 'Saving...' : 'Save Changes' }}
      </AppButton>
      
      <AppButton
        type="button"
        variant="secondary"
        @click="$emit('cancel')"
        :disabled="isLoading"
      >
        Cancel
      </AppButton>
    </div>
  </form>
</template>

<script setup lang="ts">
import { ref, reactive, watch } from 'vue'
import { userService } from '@/services/userService'
import { useAuthStore } from '@/stores/auth'
import AppInput from '@/components/common/AppInput.vue'
import AppButton from '@/components/common/AppButton.vue'
import type { User } from '@/types/user'

interface Props {
  user: User
}

const props = defineProps<Props>()
const emit = defineEmits<{
  cancel: []
  updated: [user: User]
}>()

const authStore = useAuthStore()
const isLoading = ref(false)
const successMessage = ref('')

const formData = reactive({
  username: props.user.username,
  bio: props.user.bio || '',
})

const errors = reactive({
  username: '',
  bio: '',
  general: '',
})

watch(() => props.user, (newUser) => {
  formData.username = newUser.username
  formData.bio = newUser.bio || ''
}, { immediate: true })

function validateForm(): boolean {
  errors.username = ''
  errors.bio = ''
  errors.general = ''
  
  if (formData.username && (formData.username.length < 3 || formData.username.length > 20)) {
    errors.username = 'Username must be 3-20 characters'
    return false
  }
  
  if (formData.username && !/^[a-zA-Z0-9_]+$/.test(formData.username)) {
    errors.username = 'Username can only contain letters, numbers, and underscores'
    return false
  }
  
  if (formData.bio && formData.bio.length > 500) {
    errors.bio = 'Bio cannot exceed 500 characters'
    return false
  }
  
  return true
}

async function handleSubmit() {
  if (!validateForm()) return
  
  isLoading.value = true
  errors.general = ''
  successMessage.value = ''
  
  try {
    const updateData: { username?: string; bio?: string } = {}
    
    if (formData.username !== props.user.username) {
      updateData.username = formData.username
    }
    
    if (formData.bio !== props.user.bio) {
      updateData.bio = formData.bio || undefined
    }
    
    if (Object.keys(updateData).length === 0) {
      successMessage.value = 'No changes to save'
      return
    }
    
    const updatedUser = await userService.updateProfile(updateData)
    authStore.updateUser(updatedUser)
    successMessage.value = 'Profile updated successfully!'
    emit('updated', updatedUser)
    
    setTimeout(() => {
      successMessage.value = ''
    }, 3000)
  } catch (error: any) {
    errors.general = error.response?.data?.message || 'Failed to update profile. Please try again.'
  } finally {
    isLoading.value = false
  }
}
</script>
