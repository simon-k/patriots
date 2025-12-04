<template>
  <Teleport to="body">
    <Transition name="modal">
      <div v-if="show" class="fixed inset-0 z-50 overflow-y-auto" @click.self="closeModal" role="dialog" aria-modal="true" :aria-labelledby="titleId">
        <div class="flex min-h-screen items-center justify-center p-4">
          <!-- Backdrop -->
          <div class="fixed inset-0 bg-black bg-opacity-50 transition-opacity" aria-hidden="true"></div>

          <!-- Modal -->
          <div class="relative bg-white rounded-lg shadow-xl max-w-lg w-full p-6 z-10">
            <!-- Header -->
            <div class="flex items-center justify-between mb-4">
              <h3 :id="titleId" class="text-lg font-semibold text-gray-900">
                {{ title }}
              </h3>
              <button
                type="button"
                class="text-gray-400 hover:text-gray-600 transition-colors"
                @click="closeModal"
                aria-label="Close modal"
              >
                <span class="text-2xl" aria-hidden="true">&times;</span>
              </button>
            </div>

            <!-- Content -->
            <div class="mb-6">
              <slot />
            </div>

            <!-- Footer -->
            <div v-if="$slots.footer" class="flex justify-end gap-2">
              <slot name="footer" />
            </div>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup lang="ts">
import { computed } from 'vue'

interface Props {
  show: boolean
  title: string
}

defineProps<Props>()

const emit = defineEmits<{
  close: []
}>()

const titleId = computed(() => `modal-title-${Math.random().toString(36).substr(2, 9)}`)

function closeModal() {
  emit('close')
}
</script>

<style scoped>
.modal-enter-active,
.modal-leave-active {
  transition: opacity 0.3s ease;
}

.modal-enter-from,
.modal-leave-to {
  opacity: 0;
}
</style>
