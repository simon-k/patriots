<template>
  <div class="wysiwyg-editor">
    <QuillEditor
      ref="quillEditor"
      v-model:content="content"
      :options="editorOptions"
      content-type="html"
      @textChange="handleTextChange"
      class="patriots-editor"
    />
    <div class="flex justify-between items-center mt-2 text-sm">
      <span v-if="error" class="text-patriots-red">{{ error }}</span>
      <span v-else class="text-patriots-silver">{{ characterCount }}/{{ maxLength }} characters</span>
      <span v-if="characterCount > maxLength" class="text-patriots-red font-semibold">
        Character limit exceeded!
      </span>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { QuillEditor } from '@vueup/vue-quill'
import '@vueup/vue-quill/dist/vue-quill.snow.css'

interface Props {
  modelValue: string
  maxLength?: number
  placeholder?: string
}

const props = withDefaults(defineProps<Props>(), {
  maxLength: 5000,
  placeholder: 'Share your thoughts...'
})

const emit = defineEmits<{
  'update:modelValue': [value: string]
  'characterCountExceeded': [exceeded: boolean]
}>()

const content = ref(props.modelValue)
const characterCount = ref(0)
const error = ref('')
const quillEditor = ref()

const editorOptions = {
  theme: 'snow',
  placeholder: props.placeholder,
  modules: {
    toolbar: [
      ['bold', 'italic', 'underline'],
      [{ list: 'ordered' }, { list: 'bullet' }],
      ['link'],
      [{ align: [] }],
      ['clean']
    ]
  }
}

// Calculate character count from HTML content
function getTextLength(html: string): number {
  const temp = document.createElement('div')
  temp.innerHTML = html
  return temp.textContent?.length || 0
}

function handleTextChange() {
  characterCount.value = getTextLength(content.value)
  
  if (characterCount.value > props.maxLength) {
    error.value = `Content exceeds ${props.maxLength} characters`
    emit('characterCountExceeded', true)
  } else {
    error.value = ''
    emit('characterCountExceeded', false)
  }
  
  emit('update:modelValue', content.value)
}

// Watch for external changes to modelValue
watch(() => props.modelValue, (newValue) => {
  if (newValue !== content.value) {
    content.value = newValue
    characterCount.value = getTextLength(newValue)
  }
})

// Initialize character count
watch(content, (newValue) => {
  characterCount.value = getTextLength(newValue)
}, { immediate: true })

// Expose method to get editor content
defineExpose({
  getContent: () => content.value,
  clear: () => {
    content.value = ''
    characterCount.value = 0
    error.value = ''
    // Clear the Quill editor
    if (quillEditor.value) {
      quillEditor.value.setHTML('')
    }
  }
})
</script>

<style scoped>
.wysiwyg-editor {
  @apply w-full;
}

:deep(.patriots-editor .ql-toolbar) {
  @apply border-t border-l border-r border-gray-300 rounded-t-md bg-gray-50;
}

:deep(.patriots-editor .ql-container) {
  @apply border border-gray-300 rounded-b-md min-h-[150px];
  font-family: inherit;
}

:deep(.patriots-editor .ql-editor) {
  @apply min-h-[150px] text-gray-900;
}

:deep(.patriots-editor .ql-editor.ql-blank::before) {
  @apply text-gray-400 italic;
}

:deep(.patriots-editor .ql-snow .ql-stroke) {
  stroke: #002244;
}

:deep(.patriots-editor .ql-snow .ql-fill) {
  fill: #002244;
}

:deep(.patriots-editor .ql-snow .ql-picker-label:hover .ql-stroke),
:deep(.patriots-editor .ql-snow .ql-picker-label.ql-active .ql-stroke) {
  stroke: #C60C30;
}

:deep(.patriots-editor .ql-snow .ql-picker-label:hover .ql-fill),
:deep(.patriots-editor .ql-snow .ql-picker-label.ql-active .ql-fill) {
  fill: #C60C30;
}
</style>
