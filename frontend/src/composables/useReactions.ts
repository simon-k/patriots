import { ref } from 'vue'
import type { ReactionType, TargetType, ReactionCounts } from '@/types/reaction'
import { reactionService } from '@/services/reactionService'

export function useReactions() {
  const isLoading = ref(false)
  const error = ref<string | null>(null)

  async function toggleReaction(
    targetId: string,
    targetType: TargetType,
    reactionType: ReactionType,
    currentCounts: ReactionCounts,
    userReaction: ReactionType | null,
    postId?: string
  ): Promise<{ counts: ReactionCounts; userReaction: ReactionType | null }> {
    error.value = null

    // Optimistic update
    const newCounts = { ...currentCounts }
    let newUserReaction: ReactionType | null = null

    if (userReaction === reactionType) {
      // Remove reaction
      newCounts[reactionType]--
      newCounts.total--
      newUserReaction = null
    } else {
      // Add or change reaction
      if (userReaction) {
        // Remove old reaction count
        newCounts[userReaction]--
        newCounts.total--
      }
      // Add new reaction count
      newCounts[reactionType]++
      newCounts.total++
      newUserReaction = reactionType
    }

    try {
      isLoading.value = true

      if (targetType === 'post') {
        if (userReaction === reactionType) {
          await reactionService.removePostReaction(targetId, reactionType)
        } else {
          await reactionService.addPostReaction(targetId, reactionType)
        }
      } else {
        // Reply
        if (!postId) {
          throw new Error('postId is required for reply reactions')
        }
        if (userReaction === reactionType) {
          await reactionService.removeReplyReaction(postId, targetId, reactionType)
        } else {
          await reactionService.addReplyReaction(postId, targetId, reactionType)
        }
      }

      return { counts: newCounts, userReaction: newUserReaction }
    } catch (err: any) {
      console.error('Failed to toggle reaction:', err)
      error.value = err.response?.data?.message || 'Failed to update reaction'
      
      // Revert optimistic update on error
      return { counts: currentCounts, userReaction: userReaction }
    } finally {
      isLoading.value = false
    }
  }

  return {
    isLoading,
    error,
    toggleReaction
  }
}
