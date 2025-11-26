<template>
  <div class="max-w-4xl mx-auto space-y-6">
    <!-- Back Button -->
    <AppButton @click="router.back()" variant="secondary">
      ← Back
    </AppButton>

    <!-- Loading State -->
    <div v-if="isLoading" class="flex justify-center py-12">
      <LoadingSpinner />
    </div>

    <!-- Error State -->
    <div v-else-if="error" class="text-center py-12">
      <p class="text-patriots-red mb-4">{{ error }}</p>
      <AppButton @click="loadPost">Try Again</AppButton>
    </div>

    <!-- Post Not Found -->
    <div v-else-if="!post" class="text-center py-12">
      <p class="text-gray-600 mb-4">Post not found.</p>
      <AppButton @click="router.push('/')">Go Home</AppButton>
    </div>

    <!-- Post Content -->
    <div v-else class="space-y-6">
      <PostItem
        :post="post"
        :show-full-content="true"
        @edit="handleEdit"
        @delete="handleDelete"
      />

      <!-- Replies Section -->
      <div class="bg-gray-50 rounded-lg p-6 border border-gray-200 space-y-6">
        <ReplyCreate @reply-created="handleReplyCreated" />
        
        <ReplyList
          :post-id="postId"
          :replies="replies"
          :is-loading="repliesLoading"
          :error="repliesError"
          @reload="loadReplies"
          @edit="handleEditReply"
          @delete="handleDeleteReply"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import PostItem from '@/components/post/PostItem.vue'
import ReplyCreate from '@/components/post/ReplyCreate.vue'
import ReplyList from '@/components/post/ReplyList.vue'
import AppButton from '@/components/common/AppButton.vue'
import LoadingSpinner from '@/components/common/LoadingSpinner.vue'
import { postService } from '@/services/postService'
import { useReplies } from '@/composables/useReplies'
import type { Post } from '@/types/post'

const route = useRoute()
const router = useRouter()

const post = ref<Post | null>(null)
const isLoading = ref(false)
const error = ref<string | null>(null)

const postId = route.params.postId as string
const {
  replies,
  isLoading: repliesLoading,
  error: repliesError,
  loadReplies,
  createReply,
  editReply,
  deleteReply
} = useReplies(postId)

onMounted(async () => {
  await loadPost()
  await loadReplies()
})

async function loadPost() {
  if (!postId) {
    error.value = 'Invalid post ID'
    return
  }

  isLoading.value = true
  error.value = null

  try {
    post.value = await postService.getPost(postId)
  } catch (err: any) {
    console.error('Failed to load post:', err)
    error.value = err.response?.data?.message || 'Failed to load post'
  } finally {
    isLoading.value = false
  }
}

async function handleEdit(updatedPost: Post) {
  // For now, just update the local post
  // In a full implementation, we'd call the API and refresh
  post.value = updatedPost
}

async function handleDelete(_postId: string) {
  // Navigate back to home after deletion
  router.push('/')
}

async function handleReplyCreated(content: string) {
  try {
    await createReply(content)
    // Update the reply count on the post
    if (post.value) {
      post.value.replyCount++
    }
  } catch (err) {
    console.error('Failed to create reply:', err)
  }
}

async function handleEditReply(replyId: string, content: string) {
  try {
    await editReply(replyId, content)
  } catch (err) {
    console.error('Failed to edit reply:', err)
  }
}

async function handleDeleteReply(replyId: string) {
  try {
    await deleteReply(replyId)
    // Note: We don't decrement reply count as per backend behavior
  } catch (err) {
    console.error('Failed to delete reply:', err)
  }
}
</script>
