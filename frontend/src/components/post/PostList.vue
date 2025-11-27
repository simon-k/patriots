<template>
  <div class="post-list space-y-4">
    <div v-if="isLoading && posts.length === 0" class="flex justify-center py-12">
      <LoadingSpinner />
    </div>

    <div v-else-if="error && posts.length === 0" class="text-center py-12">
      <p class="text-patriots-red mb-4">{{ error }}</p>
      <AppButton @click="$emit('reload')">Try Again</AppButton>
    </div>

    <div v-else-if="posts.length === 0" class="text-center py-12">
      <p class="text-patriots-silver">No posts yet. Be the first to share!</p>
    </div>

    <div v-else class="space-y-4">
      <PostItem
        v-for="post in posts"
        :key="post.id"
        :post="post"
        @edit="handleEdit"
        @delete="handleDelete"
      />

      <div
        v-if="hasMore"
        ref="loadMoreTrigger"
        class="flex justify-center py-8"
      >
        <LoadingSpinner v-if="isLoading" />
        <AppButton
          v-else
          @click="$emit('loadMore')"
          variant="secondary"
        >
          Load More
        </AppButton>
      </div>

      <div v-else-if="posts.length > 0" class="text-center py-8 text-patriots-silver">
        <p>You've reached the end!</p>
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
          Are you sure you want to delete this post? This action cannot be undone.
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
import { ref, onMounted, onUnmounted } from 'vue'
import PostItem from './PostItem.vue'
import WysiwygEditor from './WysiwygEditor.vue'
import AppButton from '@/components/common/AppButton.vue'
import AppModal from '@/components/common/AppModal.vue'
import LoadingSpinner from '@/components/common/LoadingSpinner.vue'
import type { Post } from '@/types/post'

interface Props {
  posts: Post[]
  isLoading: boolean
  error: string | null
  hasMore: boolean
}

defineProps<Props>()

const emit = defineEmits<{
  loadMore: []
  reload: []
  edit: [postId: string, title: string, content: string]
  delete: [postId: string]
}>()

const editingPost = ref<Post | null>(null)
const editTitle = ref('')
const editContent = ref('')
const editError = ref('')
const isSaving = ref(false)

const deletingPostId = ref<string | null>(null)
const isDeleting = ref(false)

const loadMoreTrigger = ref<HTMLElement>()
let observer: IntersectionObserver | null = null

onMounted(() => {
  // Set up intersection observer for infinite scroll
  observer = new IntersectionObserver(
    (entries) => {
      if (entries[0]?.isIntersecting) {
        emit('loadMore')
      }
    },
    { threshold: 0.1 }
  )

  if (loadMoreTrigger.value) {
    observer.observe(loadMoreTrigger.value)
  }
})

onUnmounted(() => {
  if (observer) {
    observer.disconnect()
  }
})

function handleEdit(post: Post) {
  editingPost.value = post
  editTitle.value = post.title
  editContent.value = post.content
  editError.value = ''
}

async function handleSaveEdit() {
  if (!editingPost.value || !editTitle.value.trim() || !editContent.value.trim()) return

  isSaving.value = true
  editError.value = ''

  try {
    emit('edit', editingPost.value.id, editTitle.value.trim(), editContent.value)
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
    emit('delete', deletingPostId.value)
    deletingPostId.value = null
  } catch (err: any) {
    console.error('Failed to delete post:', err)
  } finally {
    isDeleting.value = false
  }
}
</script>
