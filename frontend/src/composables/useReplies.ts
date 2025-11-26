import { ref } from 'vue'
import type { Reply } from '@/types/reply'
import { replyService } from '@/services/replyService'

export function useReplies(postId: string) {
  const replies = ref<Reply[]>([])
  const isLoading = ref(false)
  const error = ref<string | null>(null)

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
