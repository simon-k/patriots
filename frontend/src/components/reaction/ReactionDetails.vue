<template>
  <div class="reaction-details">
    <!-- Simple implementation - can be enhanced later with actual user data -->
    <div class="text-sm text-gray-600">
      {{ message }}
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { ReactionType } from '@/types/reaction'

interface Props {
  reactionType: ReactionType
  count: number
}

const props = defineProps<Props>()

const reactionLabels: Record<ReactionType, string> = {
  like: 'Like',
  love: 'Love',
  celebrate: 'Celebrate',
  insightful: 'Insightful'
}

const message = computed(() => {
  const label = reactionLabels[props.reactionType]
  const count = props.count
  return `${count} ${count === 1 ? 'person' : 'people'} reacted with ${label}`
})
</script>

<style scoped>
/* Simple tooltip-style component */
</style>
