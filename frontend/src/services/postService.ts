import api from './api';
import type { Post, PostListResponse } from '@/types/post';

interface CreatePostData {
  title: string;
  content: string;
}

interface EditPostData {
  title: string;
  content: string;
}

export const postService = {
  async getAllPosts(limit: number = 20, continuationToken?: string): Promise<PostListResponse> {
    const params = new URLSearchParams();
    params.append('limit', limit.toString());
    if (continuationToken) {
      params.append('continuationToken', continuationToken);
    }

    const response = await api.get<PostListResponse>(`/posts?${params.toString()}`);
    return response.data;
  },

  async getPost(postId: string): Promise<Post> {
    const response = await api.get<Post>(`/posts/${postId}`);
    return response.data;
  },

  async createPost(data: CreatePostData): Promise<Post> {
    const response = await api.post<Post>('/posts', data);
    return response.data;
  },

  async editPost(postId: string, data: EditPostData): Promise<Post> {
    const response = await api.patch<Post>(`/posts/${postId}`, data);
    return response.data;
  },

  async deletePost(postId: string): Promise<void> {
    await api.delete(`/posts/${postId}`);
  },
};
