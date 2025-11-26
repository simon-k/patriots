<template>
  <div class="reply-item bg-white rounded-lg p-4 border border-gray-200 hover:border-patriots-navy transition-colors">
    <div class="flex items-start justify-between mb-3">
      <div class="flex items-center gap-2">
        <div class="w-8 h-8 rounded-full bg-patriots-navy flex items-center justify-center text-white text-sm font-bold">
          {{ authorInitial }}
        </div>
        <div>
          <span class="font-semibold text-patriots-navy">{{ reply.authorUsername }}</span>
          <span v-if="reply.isEdited" class="text-gray-500 text-sm ml-2">(edited)</span>
          <div class="text-gray-500 text-sm">{{ formattedDate }}</div>
        </div>
      </div>

      <div v-if="isOwnReply" class="flex gap-2">
        <button
          @click="$emit('edit', reply)"
          class="text-patriots-navy hover:text-patriots-red transition-colors text-sm"
        >
          Edit
        </button>
        <button
          @click="$emit('delete', reply.id)"
          class="text-patriots-red hover:text-red-700 transition-colors text-sm"
        >
          Delete
        </button>
      </div>
    </div>

    <div
      class="prose prose-sm max-w-none mb-3"
      v-html="reply.content"
    />

    <!-- Reaction Counts -->
    <div class="mb-2">
      <ReactionCounts :counts="localReactionCounts" />
    </div>

    <!-- Reaction Picker -->
    <div>
      <ReactionPicker :user-reaction="localUserReaction" @react="handleReaction" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import type { Reply } from '@/types/reply'
import type { ReactionType } from '@/types/reaction'
import { useAuthStore } from '@/stores/auth'
import { useReactions } from '@/composables/useReactions'
import ReactionPicker from '@/components/reaction/ReactionPicker.vue'
import ReactionCounts from '@/components/reaction/ReactionCounts.vue'

interface Props {
  reply: Reply
  postId: string
}

const props = defineProps<Props>()

defineEmits<{
  edit: [reply: Reply]
  delete: [replyId: string]
}>()

const authStore = useAuthStore()
const { toggleReaction } = useReactions()

const localReactionCounts = ref(props.reply.reactionCounts)
const localUserReaction = ref(props.reply.userReaction || null)

const authorInitial = computed(() => {
  return props.reply.authorUsername.charAt(0).toUpperCase()
})

const isOwnReply = computed(() => {
  return authStore.user?.username === props.reply.authorUsername
})

const formattedDate = computed(() => {
  const now = new Date()
  const created = new Date(props.reply.createdAt)
  const diffMs = now.getTime() - created.getTime()
  const diffMins = Math.floor(diffMs / 60000)
  const diffHours = Math.floor(diffMs / 3600000)
  const diffDays = Math.floor(diffMs / 86400000)

  if (diffMins < 1) return 'Just now'
  if (diffMins < 60) return `${diffMins}m ago`
  if (diffHours < 24) return `${diffHours}h ago`
  if (diffDays < 7) return `${diffDays}d ago`
  
  return created.toLocaleDateString()
})

async function handleReaction(reactionType: ReactionType) {
  const result = await toggleReaction(
    props.reply.id,
    'reply',
    reactionType,
    localReactionCounts.value,
    localUserReaction.value,
    props.postId
  )
  
  localReactionCounts.value = result.counts
  localUserReaction.value = result.userReaction
}
</script>

<style scoped>
.prose :deep(a) {
  color: #002244;
  text-decoration: underline;
}

.prose :deep(a:hover) {
  color: #C60C30;
}
</style>
