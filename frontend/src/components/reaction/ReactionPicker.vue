<template>
  <div class="reaction-picker flex items-center gap-2">
    <div v-if="!isAuthenticated" class="text-sm text-gray-500">
      <button
        @click="handleLoginClick"
        class="text-patriots-navy hover:text-patriots-red transition-colors underline"
      >
        Login to react
      </button>
    </div>

    <div v-else class="flex gap-1">
      <button
        v-for="reaction in reactions"
        :key="reaction.type"
        @click="$emit('react', reaction.type)"
        :class="[
          'reaction-button px-3 py-1.5 rounded-full text-lg transition-all',
          'hover:scale-110 hover:shadow-md',
          userReaction === reaction.type
            ? 'bg-patriots-navy text-white ring-2 ring-patriots-red'
            : 'bg-gray-100 hover:bg-gray-200'
        ]"
        :title="reaction.label"
      >
        {{ reaction.emoji }}
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import type { ReactionType } from '@/types/reaction'
import { useAuthStore } from '@/stores/auth'

interface Props {
  userReaction: ReactionType | null
}

defineProps<Props>()

defineEmits<{
  react: [reactionType: ReactionType]
}>()

const router = useRouter()
const authStore = useAuthStore()
const isAuthenticated = computed(() => authStore.isAuthenticated)

const reactions = [
  { type: 'like' as ReactionType, emoji: '👍', label: 'Like' },
  { type: 'love' as ReactionType, emoji: '❤️', label: 'Love' },
  { type: 'celebrate' as ReactionType, emoji: '🎉', label: 'Celebrate' },
  { type: 'insightful' as ReactionType, emoji: '💡', label: 'Insightful' }
]

function handleLoginClick() {
  router.push('/login')
}
</script>

<style scoped>
.reaction-button {
  user-select: none;
  cursor: pointer;
}

.reaction-button:active {
  transform: scale(0.95);
}
</style>
