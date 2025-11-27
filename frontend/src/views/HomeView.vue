<template>
  <div class="max-w-4xl mx-auto space-y-6">
    <div>
      <h1 class="text-3xl font-bold text-patriots-navy mb-2">Welcome to Patriots Social</h1>
      <p class="text-gray-600">
        Connect with Patriots fans from Denmark and around the world!
      </p>
    </div>

    <!-- Post Creation -->
    <PostCreate @post-created="handlePostCreated" />

    <!-- Posts Feed -->
    <PostList
      :posts="posts"
      :is-loading="isLoading"
      :error="error"
      :has-more="hasMore"
      @load-more="handleLoadMore"
      @reload="handleReload"
      @edit="handleEditPost"
      @delete="handleDeletePost"
    />
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import PostCreate from '@/components/post/PostCreate.vue'
import PostList from '@/components/post/PostList.vue'
import { usePosts } from '@/composables/usePosts'

const {
  posts,
  isLoading,
  error,
  hasMore,
  loadPosts,
  loadMorePosts,
  createPost,
  editPost,
  deletePost
} = usePosts()

onMounted(async () => {
  await loadPosts()
})

async function handlePostCreated(title: string, content: string) {
  await createPost(title, content)
}

async function handleLoadMore() {
  if (!isLoading.value && hasMore.value) {
    await loadMorePosts()
  }
}

async function handleReload() {
  await loadPosts()
}

async function handleEditPost(postId: string, title: string, content: string) {
  await editPost(postId, title, content)
}

async function handleDeletePost(postId: string) {
  await deletePost(postId)
}
</script>
