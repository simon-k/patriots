<template>
  <div class="container mx-auto px-4 py-8 max-w-4xl">
    <div v-if="isLoading" class="flex justify-center py-12">
      <LoadingSpinner />
    </div>
    
    <div v-else-if="user" class="space-y-6">
      <div class="flex justify-between items-center">
        <h1 class="text-3xl font-bold text-patriots-navy">My Profile</h1>
        
        <div class="flex gap-3">
          <AppButton
            v-if="!isEditing"
            @click="isEditing = true"
            variant="secondary"
          >
            Edit Profile
          </AppButton>
          
          <AppButton
            @click="handleLogout"
            variant="secondary"
          >
            Logout
          </AppButton>
        </div>
      </div>
      
      <ProfileCard :user="user" />
      
      <div v-if="isEditing" class="bg-white rounded-lg shadow-md p-6 border border-patriots-silver">
        <ProfileEdit
          :user="user"
          @cancel="isEditing = false"
          @updated="handleProfileUpdated"
        />
      </div>
      
      <div class="bg-white rounded-lg shadow-md p-6 border border-patriots-silver">
        <ProfilePictureUpload
          :current-picture-url="user.profilePictureUrl"
          @updated="handleProfileUpdated"
        />
      </div>
      
      <div class="bg-white rounded-lg shadow-md p-6 border border-patriots-silver">
        <h3 class="text-lg font-semibold text-patriots-navy mb-4">Danger Zone</h3>
        <p class="text-sm text-gray-600 mb-4">
          Deleting your account is permanent and cannot be undone.
        </p>
        <AppButton
          @click="showDeleteConfirmation = true"
          variant="danger"
        >
          Delete Account
        </AppButton>
      </div>
    </div>
    
    <AppModal
      :show="showDeleteConfirmation"
      title="Delete Account"
      @close="showDeleteConfirmation = false"
    >
      <div class="space-y-4">
        <p class="text-gray-700">
          Are you sure you want to delete your account? This action cannot be undone.
        </p>
        <div class="flex gap-3 justify-end">
          <AppButton
            @click="showDeleteConfirmation = false"
            variant="secondary"
          >
            Cancel
          </AppButton>
          <AppButton
            @click="handleDeleteAccount"
            variant="danger"
            :disabled="isDeleting"
          >
            {{ isDeleting ? 'Deleting...' : 'Delete Account' }}
          </AppButton>
        </div>
      </div>
    </AppModal>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { userService } from '@/services/userService'
import ProfileCard from '@/components/user/ProfileCard.vue'
import ProfileEdit from '@/components/user/ProfileEdit.vue'
import ProfilePictureUpload from '@/components/user/ProfilePictureUpload.vue'
import AppButton from '@/components/common/AppButton.vue'
import AppModal from '@/components/common/AppModal.vue'
import LoadingSpinner from '@/components/common/LoadingSpinner.vue'
import type { User } from '@/types/user'

const router = useRouter()
const authStore = useAuthStore()

const user = ref<User | null>(authStore.user)
const isLoading = ref(false)
const isEditing = ref(false)
const showDeleteConfirmation = ref(false)
const isDeleting = ref(false)

onMounted(async () => {
  if (!authStore.user) {
    router.push('/login')
    return
  }
  
  // Refresh user data
  isLoading.value = true
  try {
    user.value = await userService.getProfile()
    authStore.updateUser(user.value)
  } catch (error) {
    console.error('Failed to load profile:', error)
  } finally {
    isLoading.value = false
  }
})

function handleProfileUpdated(updatedUser: User) {
  user.value = updatedUser
  isEditing.value = false
}

function handleLogout() {
  authStore.logout()
  router.push('/login')
}

async function handleDeleteAccount() {
  isDeleting.value = true
  
  try {
    await userService.deleteAccount()
    authStore.logout()
    router.push('/')
  } catch (error) {
    console.error('Failed to delete account:', error)
    alert('Failed to delete account. Please try again.')
  } finally {
    isDeleting.value = false
    showDeleteConfirmation.value = false
  }
}
</script>
