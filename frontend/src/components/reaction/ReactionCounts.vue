<template>
  <div v-if="hasReactions" class="reaction-counts flex items-center gap-2 text-sm">
    <div
      v-for="reaction in displayedReactions"
      :key="reaction.type"
      :class="[
        'reaction-count flex items-center gap-1 px-2 py-1 rounded-full',
        'bg-gray-100 hover:bg-gray-200 transition-colors',
        showDetails ? 'cursor-pointer' : ''
      ]"
      :title="getTooltip(reaction)"
      @click="showDetails ? $emit('showDetails', reaction.type) : null"
    >
      <span class="text-base">{{ reaction.emoji }}</span>
      <span class="text-gray-700 font-medium">{{ reaction.count }}</span>
    </div>

    <div v-if="totalCount > 0" class="total-count text-gray-500 ml-1">
      {{ totalCount }} {{ totalCount === 1 ? 'reaction' : 'reactions' }}
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { ReactionType, ReactionCounts as ReactionCountsType } from '@/types/reaction'

interface Props {
  counts: ReactionCountsType
  showDetails?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  showDetails: false
})

defineEmits<{
  showDetails: [reactionType: ReactionType]
}>()

const reactionEmojis: Record<ReactionType, string> = {
  like: '👍',
  love: '❤️',
  celebrate: '🎉',
  insightful: '💡'
}

const reactionLabels: Record<ReactionType, string> = {
  like: 'Like',
  love: 'Love',
  celebrate: 'Celebrate',
  insightful: 'Insightful'
}

const displayedReactions = computed(() => {
  const reactions: Array<{ type: ReactionType; emoji: string; count: number }> = []

  for (const [type, count] of Object.entries(props.counts)) {
    if (type !== 'total' && count > 0) {
      reactions.push({
        type: type as ReactionType,
        emoji: reactionEmojis[type as ReactionType],
        count
      })
    }
  }

  // Sort by count descending
  return reactions.sort((a, b) => b.count - a.count)
})

const totalCount = computed(() => props.counts.total)

const hasReactions = computed(() => displayedReactions.value.length > 0)

function getTooltip(reaction: { type: ReactionType; count: number }): string {
  const label = reactionLabels[reaction.type]
  const count = reaction.count
  return `${count} ${count === 1 ? label : label}`
}
</script>

<style scoped>
.reaction-count {
  user-select: none;
}
</style>
