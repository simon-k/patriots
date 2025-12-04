<template>
  <div class="post-item bg-white rounded-lg shadow-md p-6 border border-patriots-silver hover:border-patriots-navy transition-colors">
    <div class="flex items-start justify-between mb-4">
      <div class="flex items-center gap-3">
        <div class="w-10 h-10 rounded-full overflow-hidden bg-patriots-navy flex-shrink-0">
          <img 
            v-if="post.authorProfilePictureUrl" 
            :src="post.authorProfilePictureUrl" 
            :alt="post.authorUsername"
            class="w-full h-full object-cover"
          />
          <div 
            v-else 
            class="w-full h-full flex items-center justify-center text-white font-bold"
          >
            {{ authorInitial }}
          </div>
        </div>
        <div>
          <p class="font-semibold text-patriots-navy">{{ post.authorUsername }}</p>
          <p class="text-sm text-patriots-silver">
            {{ formatDate(post.createdAt) }}
            <span v-if="post.isEdited" class="italic ml-1">(edited)</span>
          </p>
        </div>
      </div>
      
      <div v-if="isOwnPost" class="flex gap-2">
        <button
          @click="$emit('edit', post)"
          class="text-patriots-silver hover:text-patriots-navy transition-colors"
          title="Edit post"
        >
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
          </svg>
        </button>
        <button
          @click="$emit('delete', post.id)"
          class="text-patriots-silver hover:text-patriots-red transition-colors"
          title="Delete post"
        >
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
          </svg>
        </button>
      </div>
    </div>

    <div
      v-if="showFullContent"
      class="mb-4"
    >
      <h2 class="text-2xl font-bold text-patriots-navy mb-3">{{ post.title }}</h2>
      <div class="post-content prose prose-sm max-w-none" v-html="post.content" />
    </div>
    <div v-else class="mb-4">
      <router-link
        :to="`/posts/${post.id}`"
        class="text-patriots-navy hover:text-patriots-red transition-colors"
      >
        <h2 class="text-xl font-bold mb-2 hover:text-patriots-red transition-colors">{{ post.title }}</h2>
        <div class="post-content-preview prose prose-sm max-w-none" v-html="contentPreview" />
        <p v-if="isLongContent" class="text-sm text-patriots-red mt-2">Read more...</p>
      </router-link>
    </div>

    <!-- Reaction Counts -->
    <div class="mb-3">
      <ReactionCounts :counts="localReactionCounts" />
    </div>

    <!-- Reaction Picker -->
    <div class="mb-4">
      <ReactionPicker :user-reaction="localUserReaction" @react="handleReaction" />
    </div>

    <div class="flex items-center gap-6 text-sm text-patriots-silver">
      <router-link
        :to="`/posts/${post.id}`"
        class="flex items-center gap-1 hover:text-patriots-navy transition-colors"
      >
        <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z" />
        </svg>
        <span>{{ post.replyCount }} {{ post.replyCount === 1 ? 'reply' : 'replies' }}</span>
      </router-link>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { useReactions } from '@/composables/useReactions'
import ReactionPicker from '@/components/reaction/ReactionPicker.vue'
import ReactionCounts from '@/components/reaction/ReactionCounts.vue'
import type { Post } from '@/types/post'
import type { ReactionType } from '@/types/reaction'

interface Props {
  post: Post
  showFullContent?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  showFullContent: false
})

defineEmits<{
  edit: [post: Post]
  delete: [postId: string]
}>()

const authStore = useAuthStore()
const { toggleReaction } = useReactions()

const localReactionCounts = ref(props.post.reactionCounts)
const localUserReaction = ref(props.post.userReaction || null)

const authorInitial = computed(() => props.post.authorUsername.charAt(0).toUpperCase())

const isOwnPost = computed(() => {
  return authStore.user?.id === props.post.authorId
})

const isLongContent = computed(() => {
  const textLength = getTextLength(props.post.content)
  return textLength > 300
})

const contentPreview = computed(() => {
  if (!isLongContent.value) return props.post.content
  
  const temp = document.createElement('div')
  temp.innerHTML = props.post.content
  const text = temp.textContent || ''
  const preview = text.substring(0, 300)
  return `<p>${preview}...</p>`
})

async function handleReaction(reactionType: ReactionType) {
  const result = await toggleReaction(
    props.post.id,
    'post',
    reactionType,
    localReactionCounts.value,
    localUserReaction.value
  )
  
  localReactionCounts.value = result.counts
  localUserReaction.value = result.userReaction
}

function getTextLength(html: string): number {
  const temp = document.createElement('div')
  temp.innerHTML = html
  return temp.textContent?.length || 0
}

function formatDate(dateString: string): string {
  const date = new Date(dateString)
  const now = new Date()
  const diffMs = now.getTime() - date.getTime()
  const diffMins = Math.floor(diffMs / 60000)
  const diffHours = Math.floor(diffMs / 3600000)
  const diffDays = Math.floor(diffMs / 86400000)

  if (diffMins < 1) return 'Just now'
  if (diffMins < 60) return `${diffMins}m ago`
  if (diffHours < 24) return `${diffHours}h ago`
  if (diffDays < 7) return `${diffDays}d ago`

  return date.toLocaleDateString('en-US', {
    month: 'short',
    day: 'numeric',
    year: date.getFullYear() !== now.getFullYear() ? 'numeric' : undefined
  })
}
</script>

<style scoped>
.post-content :deep(p) {
  @apply mb-2;
}

.post-content :deep(p:last-child) {
  @apply mb-0;
}

.post-content :deep(a) {
  @apply text-patriots-red hover:underline;
}

.post-content :deep(strong),
.post-content :deep(b) {
  @apply font-bold text-patriots-navy;
}

.post-content :deep(ul),
.post-content :deep(ol) {
  @apply ml-6 mb-2;
}

.post-content :deep(li) {
  @apply mb-1;
}

.post-content-preview {
  @apply line-clamp-6;
}
</style>
