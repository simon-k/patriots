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
        <ReplyList
          :post-id="postId"
          :replies="replies"
          :is-loading="repliesLoading"
          :error="repliesError"
          @reload="loadReplies"
          @edit="handleEditReply"
          @delete="handleDeleteReply"
        />
        
        <ReplyCreate @reply-created="handleReplyCreated" />
      </div>
    </div>

    <!-- Edit Post Modal -->
    <AppModal
      v-if="editingPost"
      :show="!!editingPost"
      title="Edit Post"
      @close="editingPost = null"
    >
      <div class="space-y-4">
        <div>
          <label for="edit-title" class="block text-sm font-medium text-gray-700 mb-1">
            Title
          </label>
          <input
            id="edit-title"
            v-model="editTitle"
            type="text"
            maxlength="200"
            placeholder="Enter post title..."
            class="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-patriots-blue focus:border-patriots-blue"
            :disabled="isSaving"
          />
        </div>

        <WysiwygEditor
          v-model="editContent"
          :max-length="5000"
          placeholder="Edit your post..."
        />

        <div v-if="editError" class="text-patriots-red text-sm">
          {{ editError }}
        </div>

        <div class="flex gap-3 justify-end">
          <AppButton
            @click="editingPost = null"
            variant="secondary"
            :disabled="isSaving"
          >
            Cancel
          </AppButton>
          <AppButton
            @click="handleSaveEdit"
            :disabled="isSaving || !editTitle.trim() || !editContent.trim()"
          >
            {{ isSaving ? 'Saving...' : 'Save Changes' }}
          </AppButton>
        </div>
      </div>
    </AppModal>

    <!-- Delete Confirmation Modal -->
    <AppModal
      v-if="deletingPostId"
      :show="!!deletingPostId"
      title="Delete Post"
      @close="deletingPostId = null"
    >
      <div class="space-y-4">
        <p class="text-gray-700">
          Are you sure you want to delete this post? This action cannot be undone and will also delete all replies.
        </p>

        <div class="flex gap-3 justify-end">
          <AppButton
            @click="deletingPostId = null"
            variant="secondary"
            :disabled="isDeleting"
          >
            Cancel
          </AppButton>
          <AppButton
            @click="handleConfirmDelete"
            variant="danger"
            :disabled="isDeleting"
          >
            {{ isDeleting ? 'Deleting...' : 'Delete Post' }}
          </AppButton>
        </div>
      </div>
    </AppModal>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import PostItem from '@/components/post/PostItem.vue'
import ReplyCreate from '@/components/post/ReplyCreate.vue'
import ReplyList from '@/components/post/ReplyList.vue'
import WysiwygEditor from '@/components/post/WysiwygEditor.vue'
import AppButton from '@/components/common/AppButton.vue'
import AppModal from '@/components/common/AppModal.vue'
import LoadingSpinner from '@/components/common/LoadingSpinner.vue'
import { postService } from '@/services/postService'
import { useReplies } from '@/composables/useReplies'
import type { Post } from '@/types/post'

const route = useRoute()
const router = useRouter()

const post = ref<Post | null>(null)
const isLoading = ref(false)
const error = ref<string | null>(null)

const editingPost = ref<Post | null>(null)
const editTitle = ref('')
const editContent = ref('')
const editError = ref('')
const isSaving = ref(false)

const deletingPostId = ref<string | null>(null)
const isDeleting = ref(false)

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
  editingPost.value = updatedPost
  editTitle.value = updatedPost.title
  editContent.value = updatedPost.content
  editError.value = ''
}

async function handleSaveEdit() {
  if (!editingPost.value || !editTitle.value.trim() || !editContent.value.trim()) return

  isSaving.value = true
  editError.value = ''

  try {
    const result = await postService.editPost(editingPost.value.id, { 
      title: editTitle.value.trim(), 
      content: editContent.value 
    })
    post.value = result
    editingPost.value = null
    editTitle.value = ''
    editContent.value = ''
  } catch (err: any) {
    editError.value = err.response?.data?.message || 'Failed to save changes'
  } finally {
    isSaving.value = false
  }
}

function handleDelete(postId: string) {
  deletingPostId.value = postId
}

async function handleConfirmDelete() {
  if (!deletingPostId.value) return

  isDeleting.value = true

  try {
    await postService.deletePost(deletingPostId.value)
    // Navigate back to home after deletion
    router.push('/')
  } catch (err) {
    console.error('Failed to delete post:', err)
    isDeleting.value = false
  }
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
