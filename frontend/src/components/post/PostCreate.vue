<template>
  <div class="post-create bg-white rounded-lg shadow-md p-6 border border-patriots-silver">
    <div v-if="!isAuthenticated" class="text-center py-8">
      <p class="text-gray-600 mb-4">Login to share your thoughts with Patriots fans!</p>
      <router-link to="/login">
        <AppButton>Login to Post</AppButton>
      </router-link>
    </div>

    <div v-else>
      <h3 class="text-lg font-semibold text-patriots-navy mb-4">Create a Post</h3>
      
      <div class="mb-4">
        <label for="post-title" class="block text-sm font-medium text-gray-700 mb-1">
          Title
        </label>
        <input
          id="post-title"
          v-model="title"
          type="text"
          maxlength="200"
          placeholder="Enter post title..."
          class="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-patriots-blue focus:border-patriots-blue"
          :disabled="isSubmitting"
        />
      </div>
      
      <WysiwygEditor
        ref="editorRef"
        v-model="content"
        :max-length="5000"
        placeholder="Share your thoughts about the Patriots..."
        @character-count-exceeded="handleCharacterExceeded"
      />
      
      <div v-if="error" class="mt-3 text-patriots-red text-sm">
        {{ error }}
      </div>
      
      <div class="flex justify-end gap-3 mt-4">
        <AppButton
          v-if="hasContent"
          type="button"
          variant="secondary"
          @click="handleClear"
          :disabled="isSubmitting"
        >
          Clear
        </AppButton>
        
        <AppButton
          type="button"
          @click="handleSubmit"
          :disabled="isSubmitting || !hasContent || characterExceeded || !title.trim()"
        >
          {{ isSubmitting ? 'Posting...' : 'Post' }}
        </AppButton>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useAuthStore } from '@/stores/auth'
import WysiwygEditor from './WysiwygEditor.vue'
import AppButton from '@/components/common/AppButton.vue'

const emit = defineEmits<{
  postCreated: [title: string, content: string]
}>()

const authStore = useAuthStore()
const isAuthenticated = computed(() => authStore.isAuthenticated)

const title = ref('')
const content = ref('')
const isSubmitting = ref(false)
const error = ref('')
const characterExceeded = ref(false)
const editorRef = ref()

// Helper to check if content has actual text (not just HTML tags)
const hasContent = computed(() => {
  if (!content.value) return false
  const temp = document.createElement('div')
  temp.innerHTML = content.value
  return (temp.textContent || '').trim().length > 0
})

function handleCharacterExceeded(exceeded: boolean) {
  characterExceeded.value = exceeded
}

async function handleSubmit() {
  if (!title.value.trim()) {
    error.value = 'Post title cannot be empty'
    return
  }

  if (!hasContent.value) {
    error.value = 'Post content cannot be empty'
    return
  }

  if (characterExceeded.value) {
    error.value = 'Post content exceeds character limit'
    return
  }

  isSubmitting.value = true
  error.value = ''

  try {
    emit('postCreated', title.value.trim(), content.value)
    // Clear editor after successful post
    title.value = ''
    content.value = ''
    editorRef.value?.clear()
  } catch (err: any) {
    error.value = err.response?.data?.message || 'Failed to create post'
  } finally {
    isSubmitting.value = false
  }
}

function handleClear() {
  title.value = ''
  content.value = ''
  error.value = ''
  editorRef.value?.clear()
}
</script>
