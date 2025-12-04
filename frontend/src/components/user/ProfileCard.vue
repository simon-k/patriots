<template>
  <div class="bg-white rounded-lg shadow-md p-6 border border-patriots-silver">
    <div class="flex items-start gap-6">
      <div class="flex-shrink-0">
        <img
          :src="user.profilePictureUrl || '/default-avatar.png'"
          :alt="user.username"
          class="w-24 h-24 rounded-full object-cover border-2 border-patriots-navy"
        />
      </div>
      
      <div class="flex-1">
        <h2 class="text-2xl font-bold text-patriots-navy">{{ user.username }}</h2>
        <p class="text-sm text-patriots-silver mb-2">{{ user.email }}</p>
        
        <p v-if="user.bio" class="text-gray-700 mt-3">{{ user.bio }}</p>
        <p v-else class="text-patriots-silver italic mt-3">No bio yet</p>
        
        <p class="text-xs text-patriots-silver mt-4">
          Joined {{ formatDate(user.createdAt) }}
        </p>
      </div>
      
      <div v-if="showActions" class="flex-shrink-0">
        <slot name="actions"></slot>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import type { User } from '@/types/user'

interface Props {
  user: User
  showActions?: boolean
}

defineProps<Props>()

function formatDate(dateString: string): string {
  const date = new Date(dateString)
  return date.toLocaleDateString('en-US', { 
    year: 'numeric', 
    month: 'long', 
    day: 'numeric' 
  })
}
</script>
