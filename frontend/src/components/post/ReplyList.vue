<template>
  <div class="reply-list space-y-3">
    <div class="flex items-center justify-between mb-4">
      <h3 class="text-lg font-semibold text-patriots-navy">
        Replies {{ replies.length > 0 ? `(${replies.length})` : '' }}
      </h3>
    </div>

    <div v-if="isLoading && replies.length === 0" class="flex justify-center py-8">
      <LoadingSpinner />
    </div>

    <div v-else-if="error && replies.length === 0" class="text-center py-8">
      <p class="text-patriots-red mb-4">{{ error }}</p>
      <AppButton @click="$emit('reload')">Try Again</AppButton>
    </div>

    <div v-else-if="replies.length === 0" class="text-center py-8 text-gray-500">
      <p>No replies yet. Be the first to reply!</p>
    </div>

    <div v-else class="space-y-3">
      <ReplyItem
        v-for="reply in replies"
        :key="reply.id"
        :reply="reply"
        :post-id="postId"
        @edit="handleEdit"
        @delete="handleDelete"
      />
    </div>

    <!-- Edit Reply Modal -->
    <AppModal
      v-if="editingReply"
      :show="!!editingReply"
      title="Edit Reply"
      @close="editingReply = null"
    >
      <div class="space-y-4">
        <WysiwygEditor
          v-model="editContent"
          :max-length="2000"
          placeholder="Edit your reply..."
        />

        <div v-if="editError" class="text-patriots-red text-sm">
          {{ editError }}
        </div>

        <div class="flex gap-3 justify-end">
          <AppButton
            @click="editingReply = null"
            variant="secondary"
            :disabled="isSaving"
          >
            Cancel
          </AppButton>
          <AppButton
            @click="handleSaveEdit"
            :disabled="isSaving || !editContent.trim()"
          >
            {{ isSaving ? 'Saving...' : 'Save Changes' }}
          </AppButton>
        </div>
      </div>
    </AppModal>

    <!-- Delete Confirmation Modal -->
    <AppModal
      v-if="deletingReplyId"
      :show="!!deletingReplyId"
      title="Delete Reply"
      @close="deletingReplyId = null"
    >
      <div class="space-y-4">
        <p class="text-gray-700">
          Are you sure you want to delete this reply? This action cannot be undone.
        </p>

        <div class="flex gap-3 justify-end">
          <AppButton
            @click="deletingReplyId = null"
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
            {{ isDeleting ? 'Deleting...' : 'Delete Reply' }}
          </AppButton>
        </div>
      </div>
    </AppModal>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import ReplyItem from './ReplyItem.vue'
import WysiwygEditor from './WysiwygEditor.vue'
import AppButton from '@/components/common/AppButton.vue'
import AppModal from '@/components/common/AppModal.vue'
import LoadingSpinner from '@/components/common/LoadingSpinner.vue'
import type { Reply } from '@/types/reply'

interface Props {
  postId: string
  replies: Reply[]
  isLoading: boolean
  error: string | null
}

defineProps<Props>()

const emit = defineEmits<{
  reload: []
  edit: [replyId: string, content: string]
  delete: [replyId: string]
}>()

const editingReply = ref<Reply | null>(null)
const editContent = ref('')
const editError = ref('')
const isSaving = ref(false)

const deletingReplyId = ref<string | null>(null)
const isDeleting = ref(false)

function handleEdit(reply: Reply) {
  editingReply.value = reply
  editContent.value = reply.content
  editError.value = ''
}

async function handleSaveEdit() {
  if (!editingReply.value || !editContent.value.trim()) return

  isSaving.value = true
  editError.value = ''

  try {
    emit('edit', editingReply.value.id, editContent.value)
    editingReply.value = null
    editContent.value = ''
  } catch (err: any) {
    editError.value = err.response?.data?.message || 'Failed to save changes'
  } finally {
    isSaving.value = false
  }
}

function handleDelete(replyId: string) {
  deletingReplyId.value = replyId
}

async function handleConfirmDelete() {
  if (!deletingReplyId.value) return

  isDeleting.value = true

  try {
    emit('delete', deletingReplyId.value)
    deletingReplyId.value = null
  } catch (err: any) {
    console.error('Failed to delete reply:', err)
  } finally {
    isDeleting.value = false
  }
}
</script>
