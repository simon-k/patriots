import api from './api';
import type { Post, PostListResponse } from '@/types/post';

/**
 * Data required to create a new post
 */
interface CreatePostData {
  title: string;
  content: string;
}

/**
 * Data for editing an existing post
 */
interface EditPostData {
  title: string;
  content: string;
}

/**
 * Post service for managing post creation, retrieval, updates, and deletion
 */
export const postService = {
  /**
   * Get all posts with cursor-based pagination
   * @param limit - Maximum number of posts to return (default: 20, max: 100)
   * @param continuationToken - Optional token from previous request for next page
   * @returns Post list with posts and continuation token for pagination
   */
  async getAllPosts(limit: number = 20, continuationToken?: string): Promise<PostListResponse> {
    const params = new URLSearchParams();
    params.append('limit', limit.toString());
    if (continuationToken) {
      params.append('continuationToken', continuationToken);
    }

    const response = await api.get<PostListResponse>(`/posts?${params.toString()}`);
    return response.data;
  },

  /**
   * Get a single post by ID
   * @param postId - Unique identifier of the post
   * @returns Post data
   * @throws Error if post not found
   */
  async getPost(postId: string): Promise<Post> {
    const response = await api.get<Post>(`/posts/${postId}`);
    return response.data;
  },

  /**
   * Create a new post (requires authentication)
   * @param data - Post title and HTML content (max 5000 chars)
   * @returns Created post with generated ID and metadata
   * @throws Error if validation fails or user not authenticated
   */
  async createPost(data: CreatePostData): Promise<Post> {
    const response = await api.post<Post>('/posts', data);
    return response.data;
  },

  /**
   * Edit an existing post (author only)
   * @param postId - ID of the post to edit
   * @param data - Updated title and content
   * @returns Updated post with isEdited flag set
   * @throws Error if not authorized or post not found
   */
  async editPost(postId: string, data: EditPostData): Promise<Post> {
    const response = await api.patch<Post>(`/posts/${postId}`, data);
    return response.data;
  },

  /**
   * Delete a post (author only)
   * @param postId - ID of the post to delete
   * @throws Error if not authorized or post not found
   */
  async deletePost(postId: string): Promise<void> {
    await api.delete(`/posts/${postId}`);
  },
};
