<template>
  <div class="flex justify-center items-center" :class="containerClass">
    <div :class="spinnerClass" class="animate-spin rounded-full border-4 border-patriots-silver border-t-patriots-red"></div>
    <span v-if="text" :class="textClass" class="ml-3 text-gray-700">{{ text }}</span>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'

interface Props {
  size?: 'sm' | 'md' | 'lg'
  text?: string
  fullScreen?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  size: 'md',
  fullScreen: false,
})

const sizeMap = {
  sm: { spinner: 'h-6 w-6', text: 'text-sm' },
  md: { spinner: 'h-10 w-10', text: 'text-base' },
  lg: { spinner: 'h-16 w-16', text: 'text-lg' },
}

const spinnerClass = computed(() => sizeMap[props.size].spinner)
const textClass = computed(() => sizeMap[props.size].text)
const containerClass = computed(() => (props.fullScreen ? 'min-h-screen' : 'py-8'))
</script>
