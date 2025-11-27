import api from './api'
import type { Reply, CreateReplyRequest, EditReplyRequest } from '@/types/reply'

export const replyService = {
  async getReplies(postId: string): Promise<Reply[]> {
    const response = await api.get(`/posts/${postId}/replies`)
    return response.data
  },

  async createReply(postId: string, content: string): Promise<Reply> {
    const request: CreateReplyRequest = { content }
    const response = await api.post(`/posts/${postId}/replies`, request)
    return response.data
  },

  async editReply(postId: string, replyId: string, content: string): Promise<Reply> {
    const request: EditReplyRequest = { content }
    const response = await api.patch(`/posts/${postId}/replies/${replyId}`, request)
    return response.data
  },

  async deleteReply(postId: string, replyId: string): Promise<void> {
    await api.delete(`/posts/${postId}/replies/${replyId}`)
  }
}
