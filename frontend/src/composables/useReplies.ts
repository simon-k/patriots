import { ref } from 'vue'
import type { Reply } from '@/types/reply'
import { replyService } from '@/services/replyService'

/**
 * Composable for managing reply state and operations for a specific post
 * Provides reactive reply list and CRUD operations
 * 
 * @param postId - ID of the post to manage replies for
 * @returns Object containing:
 *   - replies: Reactive array of replies sorted chronologically
 *   - isLoading: Reactive loading state
 *   - error: Reactive error message
 *   - loadReplies: Function to load all replies for the post
 *   - createReply: Function to create new reply
 *   - editReply: Function to edit existing reply
 *   - deleteReply: Function to delete reply
 * 
 * @example
 * const { replies, loadReplies, createReply } = useReplies(postId)
 * await loadReplies()
 * await createReply('<p>Great post!</p>')
 */
export function useReplies(postId: string) {
  const replies = ref<Reply[]>([])
  const isLoading = ref(false)
  const error = ref<string | null>(null)

  /**
   * Load all replies for the post, sorted chronologically (oldest first)
   */
  async function loadReplies() {
    isLoading.value = true
    error.value = null

    try {
      replies.value = await replyService.getReplies(postId)
    } catch (err: any) {
      console.error('Failed to load replies:', err)
      error.value = err.response?.data?.message || 'Failed to load replies'
    } finally {
      isLoading.value = false
    }
  }

  /**
   * Create a new reply and add it to the list
   * @param content - HTML content of the reply (max 2000 chars)
   * @throws Error if creation fails or user not authenticated
   */
  async function createReply(content: string) {
    isLoading.value = true
    error.value = null

    try {
      const newReply = await replyService.createReply(postId, content)
      replies.value.push(newReply)
    } catch (err: any) {
      console.error('Failed to create reply:', err)
      error.value = err.response?.data?.message || 'Failed to create reply'
      throw err
    } finally {
      isLoading.value = false
    }
  }

  /**
   * Edit an existing reply (author only)
   * @param replyId - ID of reply to edit
   * @param content - Updated HTML content
   * @throws Error if edit fails or unauthorized
   */
  async function editReply(replyId: string, content: string) {
    isLoading.value = true
    error.value = null

    try {
      const updatedReply = await replyService.editReply(postId, replyId, content)
      const index = replies.value.findIndex(r => r.id === replyId)
      if (index !== -1) {
        replies.value[index] = updatedReply
      }
    } catch (err: any) {
      console.error('Failed to edit reply:', err)
      error.value = err.response?.data?.message || 'Failed to edit reply'
      throw err
    } finally {
      isLoading.value = false
    }
  }

  /**
   * Delete a reply (author only) and remove from list
   * @param replyId - ID of reply to delete
   * @throws Error if deletion fails or unauthorized
   */
  async function deleteReply(replyId: string) {
    isLoading.value = true
    error.value = null

    try {
      await replyService.deleteReply(postId, replyId)
      replies.value = replies.value.filter(r => r.id !== replyId)
    } catch (err: any) {
      console.error('Failed to delete reply:', err)
      error.value = err.response?.data?.message || 'Failed to delete reply'
      throw err
    } finally {
      isLoading.value = false
    }
  }

  return {
    replies,
    isLoading,
    error,
    loadReplies,
    createReply,
    editReply,
    deleteReply
  }
}
