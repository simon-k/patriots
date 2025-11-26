<template>
  <div class="min-h-screen flex items-center justify-center bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
    <div class="max-w-md w-full">
      <div class="text-center mb-8">
        <h1 class="text-3xl font-bold text-patriots-navy">Patriots Social</h1>
        <p class="mt-2 text-sm text-patriots-silver">
          Join the Patriots community
        </p>
      </div>
      
      <div class="bg-white py-8 px-6 shadow-lg rounded-lg border border-patriots-silver">
        <RegisterForm />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import RegisterForm from '@/components/auth/RegisterForm.vue'
</script>
