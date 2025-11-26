<template>
  <div class="space-y-4">
    <h3 class="text-lg font-semibold text-patriots-navy">Profile Picture</h3>
    
    <div class="flex items-start gap-6">
      <div class="flex-shrink-0">
        <img
          :src="previewUrl || currentPictureUrl || '/default-avatar.png'"
          alt="Profile preview"
          class="w-32 h-32 rounded-full object-cover border-2 border-patriots-navy"
        />
      </div>
      
      <div class="flex-1 space-y-3">
        <div>
          <input
            ref="fileInput"
            type="file"
            accept="image/jpeg,image/jpg,image/png,image/gif"
            @change="handleFileSelect"
            class="hidden"
          />
          
          <AppButton
            type="button"
            @click="fileInput?.click()"
            :disabled="isUploading"
          >
            Choose Image
          </AppButton>
        </div>
        
        <p class="text-sm text-patriots-silver">
          JPG, PNG, or GIF. Max size: 5MB. Image will be resized to 400x400px.
        </p>
        
        <div v-if="selectedFile" class="text-sm">
          <p class="text-gray-700">Selected: {{ selectedFile.name }}</p>
          <p class="text-patriots-silver">
            Size: {{ formatFileSize(selectedFile.size) }}
          </p>
        </div>
        
        <div v-if="errors.file" class="text-patriots-red text-sm">
          {{ errors.file }}
        </div>
        
        <div v-if="errors.general" class="text-patriots-red text-sm">
          {{ errors.general }}
        </div>
        
        <div v-if="successMessage" class="text-green-600 text-sm">
          {{ successMessage }}
        </div>
        
        <div v-if="selectedFile" class="flex gap-3">
          <AppButton
            type="button"
            @click="handleUpload"
            :disabled="isUploading"
          >
            {{ isUploading ? 'Uploading...' : 'Upload' }}
          </AppButton>
          
          <AppButton
            type="button"
            variant="secondary"
            @click="handleCancel"
            :disabled="isUploading"
          >
            Cancel
          </AppButton>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { userService } from '@/services/userService'
import { useAuthStore } from '@/stores/auth'
import AppButton from '@/components/common/AppButton.vue'
import type { User } from '@/types/user'

interface Props {
  currentPictureUrl?: string | null
}

defineProps<Props>()
const emit = defineEmits<{
  updated: [user: User]
}>()

const authStore = useAuthStore()
const fileInput = ref<HTMLInputElement>()
const selectedFile = ref<File>()
const previewUrl = ref<string>()
const isUploading = ref(false)
const successMessage = ref('')

const errors = ref({
  file: '',
  general: '',
})

const MAX_FILE_SIZE = 5 * 1024 * 1024 // 5MB

function formatFileSize(bytes: number): string {
  if (bytes < 1024) return bytes + ' B'
  if (bytes < 1024 * 1024) return (bytes / 1024).toFixed(1) + ' KB'
  return (bytes / (1024 * 1024)).toFixed(1) + ' MB'
}

function validateFile(file: File): boolean {
  errors.value.file = ''
  
  const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/gif']
  if (!allowedTypes.includes(file.type)) {
    errors.value.file = 'Only JPEG, PNG, and GIF images are allowed'
    return false
  }
  
  if (file.size > MAX_FILE_SIZE) {
    errors.value.file = 'File size must be less than 5MB'
    return false
  }
  
  return true
}

function handleFileSelect(event: Event) {
  const target = event.target as HTMLInputElement
  const file = target.files?.[0]
  
  if (!file) return
  
  if (!validateFile(file)) {
    target.value = ''
    return
  }
  
  selectedFile.value = file
  errors.value.file = ''
  errors.value.general = ''
  successMessage.value = ''
  
  // Create preview
  const reader = new FileReader()
  reader.onload = (e) => {
    previewUrl.value = e.target?.result as string
  }
  reader.readAsDataURL(file)
}

async function handleUpload() {
  if (!selectedFile.value) return
  
  isUploading.value = true
  errors.value.general = ''
  successMessage.value = ''
  
  try {
    const updatedUser = await userService.uploadProfilePicture(selectedFile.value)
    authStore.updateUser(updatedUser)
    successMessage.value = 'Profile picture updated successfully!'
    emit('updated', updatedUser)
    
    // Reset after successful upload
    setTimeout(() => {
      handleCancel()
      successMessage.value = ''
    }, 2000)
  } catch (error: any) {
    errors.value.general = error.response?.data?.message || 'Failed to upload profile picture. Please try again.'
  } finally {
    isUploading.value = false
  }
}

function handleCancel() {
  selectedFile.value = undefined
  previewUrl.value = undefined
  errors.value.file = ''
  errors.value.general = ''
  if (fileInput.value) {
    fileInput.value.value = ''
  }
}
</script>
