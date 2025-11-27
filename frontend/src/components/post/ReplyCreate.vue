<template>
  <div class="reply-create bg-white rounded-lg p-4 border border-gray-300 shadow-sm">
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
        @character-count-exceeded="handleCharacterExceeded"
      />

      <div class="flex gap-3 justify-end">
        <AppButton
          @click="handleClear"
          variant="secondary"
          :disabled="isSubmitting || !hasContent"
        >
          Clear
        </AppButton>
        <AppButton
          @click="handleSubmit"
          :disabled="isSubmitting || !hasContent || characterExceeded"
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

// Helper to check if content has actual text (not just HTML tags)
const hasContent = computed(() => {
  if (!content.value) return false
  const temp = document.createElement('div')
  temp.innerHTML = content.value
  return (temp.textContent || '').trim().length > 0
})

function handleLoginClick() {
  router.push('/login')
}

function handleCharacterExceeded(exceeded: boolean) {
  characterExceeded.value = exceeded
}

async function handleSubmit() {
  if (!hasContent.value || characterExceeded.value) return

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
