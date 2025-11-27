import { ref } from 'vue'
import { postService } from '@/services/postService'
import type { Post } from '@/types/post'

export function usePosts() {
  const posts = ref<Post[]>([])
  const isLoading = ref(false)
  const error = ref<string | null>(null)
  const continuationToken = ref<string | null>(null)
  const hasMore = ref(true)

  async function loadPosts(limit: number = 20) {
    isLoading.value = true
    error.value = null

    try {
      const response = await postService.getAllPosts(limit)
      posts.value = response.posts
      continuationToken.value = response.continuationToken
      hasMore.value = !!response.continuationToken
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to load posts'
      console.error('Failed to load posts:', err)
    } finally {
      isLoading.value = false
    }
  }

  async function loadMorePosts(limit: number = 20) {
    if (!hasMore.value || isLoading.value) return

    isLoading.value = true
    error.value = null

    try {
      const response = await postService.getAllPosts(limit, continuationToken.value || undefined)
      posts.value.push(...response.posts)
      continuationToken.value = response.continuationToken
      hasMore.value = !!response.continuationToken
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to load more posts'
      console.error('Failed to load more posts:', err)
    } finally {
      isLoading.value = false
    }
  }

  async function createPost(title: string, content: string) {
    isLoading.value = true
    error.value = null

    try {
      const newPost = await postService.createPost({ title, content })
      posts.value.unshift(newPost) // Add to beginning of list
      return newPost
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to create post'
      console.error('Failed to create post:', err)
      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function editPost(postId: string, title: string, content: string) {
    isLoading.value = true
    error.value = null

    try {
      const updatedPost = await postService.editPost(postId, { title, content })
      const index = posts.value.findIndex(p => p.id === postId)
      if (index !== -1) {
        posts.value[index] = updatedPost
      }
      return updatedPost
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to edit post'
      console.error('Failed to edit post:', err)
      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function deletePost(postId: string) {
    isLoading.value = true
    error.value = null

    try {
      await postService.deletePost(postId)
      posts.value = posts.value.filter(p => p.id !== postId)
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to delete post'
      console.error('Failed to delete post:', err)
      throw err
    } finally {
      isLoading.value = false
    }
  }

  return {
    posts,
    isLoading,
    error,
    hasMore,
    loadPosts,
    loadMorePosts,
    createPost,
    editPost,
    deletePost,
  }
}
