import axios from 'axios'
import type { Reply, CreateReplyRequest, EditReplyRequest } from '@/types/reply'

const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000'

export const replyService = {
  async getReplies(postId: string): Promise<Reply[]> {
    const response = await axios.get(`${API_URL}/api/posts/${postId}/replies`)
    return response.data
  },

  async createReply(postId: string, content: string): Promise<Reply> {
    const token = localStorage.getItem('token')
    const request: CreateReplyRequest = { content }
    
    const response = await axios.post(
      `${API_URL}/api/posts/${postId}/replies`,
      request,
      {
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    )
    return response.data
  },

  async editReply(postId: string, replyId: string, content: string): Promise<Reply> {
    const token = localStorage.getItem('token')
    const request: EditReplyRequest = { content }
    
    const response = await axios.patch(
      `${API_URL}/api/posts/${postId}/replies/${replyId}`,
      request,
      {
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    )
    return response.data
  },

  async deleteReply(postId: string, replyId: string): Promise<void> {
    const token = localStorage.getItem('token')
    
    await axios.delete(
      `${API_URL}/api/posts/${postId}/replies/${replyId}`,
      {
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    )
  }
}
