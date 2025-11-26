import axios from 'axios'
import type { ReactionType, AddReactionRequest } from '@/types/reaction'

const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000'

export const reactionService = {
  async addPostReaction(postId: string, reactionType: ReactionType): Promise<void> {
    const token = localStorage.getItem('token')
    const request: AddReactionRequest = { reactionType }
    
    await axios.post(
      `${API_URL}/api/posts/${postId}/reactions`,
      request,
      {
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    )
  },

  async removePostReaction(postId: string, reactionType: ReactionType): Promise<void> {
    const token = localStorage.getItem('token')
    
    await axios.delete(
      `${API_URL}/api/posts/${postId}/reactions/${reactionType}`,
      {
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    )
  },

  async addReplyReaction(postId: string, replyId: string, reactionType: ReactionType): Promise<void> {
    const token = localStorage.getItem('token')
    const request: AddReactionRequest = { reactionType }
    
    await axios.post(
      `${API_URL}/api/posts/${postId}/replies/${replyId}/reactions`,
      request,
      {
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    )
  },

  async removeReplyReaction(postId: string, replyId: string, reactionType: ReactionType): Promise<void> {
    const token = localStorage.getItem('token')
    
    await axios.delete(
      `${API_URL}/api/posts/${postId}/replies/${replyId}/reactions/${reactionType}`,
      {
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    )
  }
}
