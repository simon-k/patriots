import { ref } from 'vue'
import type { ReactionType, TargetType, ReactionCounts } from '@/types/reaction'
import { reactionService } from '@/services/reactionService'

/**
 * Composable for managing emoji reactions with optimistic UI updates
 * Implements toggle logic: clicking same reaction removes it, clicking different reaction changes it
 * 
 * @returns Object containing:
 *   - isLoading: Reactive loading state
 *   - error: Reactive error message
 *   - toggleReaction: Function to add/remove/change reactions with optimistic updates
 * 
 * @example
 * const { toggleReaction } = useReactions()
 * const result = await toggleReaction(postId, 'post', 'like', currentCounts, userReaction)
 * // Result includes updated counts and user's new reaction state
 */
export function useReactions() {
  const isLoading = ref(false)
  const error = ref<string | null>(null)

  /**
   * Toggle a reaction on a post or reply with optimistic UI update
   * If user already has this reaction: removes it
   * If user has different reaction: changes to new reaction
   * If user has no reaction: adds new reaction
   * 
   * @param targetId - ID of the post or reply being reacted to
   * @param targetType - Type of target ('post' or 'reply')
   * @param reactionType - Type of emoji reaction (like, love, celebrate, insightful)
   * @param currentCounts - Current reaction counts on the target
   * @param userReaction - User's current reaction (null if none)
   * @param postId - Required if targetType is 'reply' (for partition key)
   * @returns Object with updated counts and user's new reaction state
   *          On error, returns original counts (optimistic update reverted)
   */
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
