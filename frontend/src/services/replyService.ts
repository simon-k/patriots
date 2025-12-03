import api from './api'
import type { Reply, CreateReplyRequest, EditReplyRequest } from '@/types/reply'

/**
 * Reply service for managing threaded conversations on posts
 */
export const replyService = {
  /**
   * Get all replies for a post, sorted chronologically (oldest first)
   * @param postId - ID of the post to get replies for
   * @returns List of replies in chronological order
   */
  async getReplies(postId: string): Promise<Reply[]> {
    const response = await api.get(`/posts/${postId}/replies`)
    return response.data
  },

  /**
   * Create a new reply to a post (requires authentication)
   * @param postId - ID of the post being replied to
   * @param content - HTML content of the reply (max 2000 chars)
   * @returns Created reply with generated ID and metadata
   * @throws Error if validation fails or user not authenticated
   */
  async createReply(postId: string, content: string): Promise<Reply> {
    const request: CreateReplyRequest = { content }
    const response = await api.post(`/posts/${postId}/replies`, request)
    return response.data
  },

  /**
   * Edit an existing reply (author only)
   * @param postId - ID of the parent post
   * @param replyId - ID of the reply to edit
   * @param content - Updated HTML content
   * @returns Updated reply with isEdited flag set
   * @throws Error if not authorized or reply not found
   */
  async editReply(postId: string, replyId: string, content: string): Promise<Reply> {
    const request: EditReplyRequest = { content }
    const response = await api.patch(`/posts/${postId}/replies/${replyId}`, request)
    return response.data
  },

  /**
   * Delete a reply (author only, decrements parent post reply count)
   * @param postId - ID of the parent post
   * @param replyId - ID of the reply to delete
   * @throws Error if not authorized or reply not found
   */
  async deleteReply(postId: string, replyId: string): Promise<void> {
    await api.delete(`/posts/${postId}/replies/${replyId}`)
  }
}
