<template>
  <div class="reply-create bg-gray-50 rounded-lg p-4 border border-gray-200">
    <div v-if="!isAuthenticated" class="text-center py-4">
      <p class="text-gray-600 mb-3">You must be logged in to reply</p>
      <AppButton @click="handleLoginClick">
        Login to Reply
      </AppButton>
    </div>

    <div v-else class="space-y-3">
      <WysiwygEditor
        ref="editorRef"
        v-model="content"
        :max-length="2000"
        placeholder="Write a reply..."
        @character-count-exceeded="characterExceeded = true"
      />

      <div class="flex gap-3 justify-end">
        <AppButton
          @click="handleClear"
          variant="secondary"
          :disabled="isSubmitting || !content.trim()"
        >
          Clear
        </AppButton>
        <AppButton
          @click="handleSubmit"
          :disabled="isSubmitting || !content.trim() || characterExceeded"
        >
          {{ isSubmitting ? 'Posting...' : 'Post Reply' }}
        </AppButton>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import WysiwygEditor from './WysiwygEditor.vue'
import AppButton from '@/components/common/AppButton.vue'
import { useAuthStore } from '@/stores/auth'

const emit = defineEmits<{
  replyCreated: [content: string]
}>()

const router = useRouter()
const authStore = useAuthStore()
const isAuthenticated = computed(() => authStore.isAuthenticated)

const content = ref('')
const characterExceeded = ref(false)
const isSubmitting = ref(false)
const editorRef = ref<InstanceType<typeof WysiwygEditor>>()

function handleLoginClick() {
  router.push('/login')
}

async function handleSubmit() {
  if (!content.value.trim() || characterExceeded.value) return

  isSubmitting.value = true

  try {
    emit('replyCreated', content.value)
    content.value = ''
    if (editorRef.value) {
      editorRef.value.clear()
    }
  } catch (err) {
    console.error('Failed to create reply:', err)
  } finally {
    isSubmitting.value = false
  }
}

function handleClear() {
  content.value = ''
  if (editorRef.value) {
    editorRef.value.clear()
  }
  characterExceeded.value = false
}
</script>
