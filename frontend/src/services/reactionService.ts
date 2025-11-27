import api from './api'
import type { ReactionType, AddReactionRequest } from '@/types/reaction'

export const reactionService = {
  async addPostReaction(postId: string, reactionType: ReactionType): Promise<void> {
    const request: AddReactionRequest = { reactionType }
    await api.post(`/posts/${postId}/reactions`, request)
  },

  async removePostReaction(postId: string, reactionType: ReactionType): Promise<void> {
    await api.delete(`/posts/${postId}/reactions/${reactionType}`)
  },

  async addReplyReaction(postId: string, replyId: string, reactionType: ReactionType): Promise<void> {
    const request: AddReactionRequest = { reactionType }
    await api.post(`/posts/${postId}/replies/${replyId}/reactions`, request)
  },

  async removeReplyReaction(postId: string, replyId: string, reactionType: ReactionType): Promise<void> {
    await api.delete(`/posts/${postId}/replies/${replyId}/reactions/${reactionType}`)
  }
}
