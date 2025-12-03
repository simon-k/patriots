import { ref } from 'vue'
import { postService } from '@/services/postService'
import type { Post } from '@/types/post'

/**
 * Composable for managing post state and operations with pagination support
 * Provides reactive post list, loading states, and CRUD operations
 * 
 * @returns Object containing:
 *   - posts: Reactive array of posts
 *   - isLoading: Reactive loading state
 *   - error: Reactive error message
 *   - continuationToken: Token for pagination
 *   - hasMore: Boolean indicating if more posts are available
 *   - loadPosts: Function to load initial posts
 *   - loadMorePosts: Function for infinite scroll pagination
 *   - createPost: Function to create new post
 *   - editPost: Function to edit existing post
 *   - deletePost: Function to delete post
 *   - getPostById: Function to fetch single post by ID
 * 
 * @example
 * const { posts, isLoading, loadPosts, createPost } = usePosts()
 * await loadPosts(20)
 * await createPost('Title', '<p>Content</p>')
 */
export function usePosts() {
  const posts = ref<Post[]>([])
  const isLoading = ref(false)
  const error = ref<string | null>(null)
  const continuationToken = ref<string | null>(null)
  const hasMore = ref(true)

  /**
   * Load initial batch of posts
   * @param limit - Number of posts to load (default: 20, max: 100)
   */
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

  /**
   * Load next page of posts for infinite scroll
   * Uses continuationToken from previous request
   * @param limit - Number of posts to load (default: 20)
   */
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

  /**
   * Create a new post and add it to the beginning of the list
   * @param title - Post title
   * @param content - HTML content (max 5000 chars)
   * @returns Created post
   * @throws Error if creation fails
   */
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

  /**
   * Edit an existing post (author only)
   * @param postId - ID of post to edit
   * @param title - Updated title
   * @param content - Updated HTML content
   * @returns Updated post
   * @throws Error if edit fails or unauthorized
   */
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
