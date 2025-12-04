import api from './api'
import type { ReactionType, AddReactionRequest } from '@/types/reaction'

/**
 * Reaction service for managing emoji reactions on posts and replies
 * Implements toggle logic: adding same reaction twice will remove it
 */
export const reactionService = {
  /**
   * Add emoji reaction to a post (requires authentication)
   * Toggle logic: if user already has this reaction, it will be removed instead
   * @param postId - ID of the post to react to
   * @param reactionType - Type of emoji (like, love, celebrate, insightful)
   * @throws Error if user not authenticated
   */
  async addPostReaction(postId: string, reactionType: ReactionType): Promise<void> {
    const request: AddReactionRequest = { reactionType }
    await api.post(`/posts/${postId}/reactions`, request)
  },

  /**
   * Remove emoji reaction from a post
   * @param postId - ID of the post
   * @param reactionType - Type of emoji to remove
   * @throws Error if reaction not found
   */
  async removePostReaction(postId: string, reactionType: ReactionType): Promise<void> {
    await api.delete(`/posts/${postId}/reactions/${reactionType}`)
  },

  /**
   * Add emoji reaction to a reply (requires authentication)
   * Toggle logic: if user already has this reaction, it will be removed instead
   * @param postId - ID of the parent post
   * @param replyId - ID of the reply to react to
   * @param reactionType - Type of emoji (like, love, celebrate, insightful)
   * @throws Error if user not authenticated
   */
  async addReplyReaction(postId: string, replyId: string, reactionType: ReactionType): Promise<void> {
    const request: AddReactionRequest = { reactionType }
    await api.post(`/posts/${postId}/replies/${replyId}/reactions`, request)
  },

  /**
   * Remove emoji reaction from a reply
   * @param postId - ID of the parent post
   * @param replyId - ID of the reply
   * @param reactionType - Type of emoji to remove
   * @throws Error if reaction not found
   */
  async removeReplyReaction(postId: string, replyId: string, reactionType: ReactionType): Promise<void> {
    await api.delete(`/posts/${postId}/replies/${replyId}/reactions/${reactionType}`)
  }
}
