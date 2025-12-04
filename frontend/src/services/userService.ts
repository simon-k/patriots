import api from './api';
import type { UserProfile } from '@/types/user';

/**
 * Data for updating user profile
 */
interface UpdateProfileData {
  username?: string;
  bio?: string;
}

/**
 * User service for managing user profiles and account operations
 */
export const userService = {
  /**
   * Get current authenticated user's profile
   * @returns User profile data
   * @throws Error if not authenticated
   */
  async getProfile(): Promise<UserProfile> {
    const response = await api.get<UserProfile>('/users/me');
    return response.data;
  },

  /**
   * Update current user's profile information
   * @param data - Updated username and/or bio (bio max 500 chars)
   * @returns Updated user profile
   * @throws Error if validation fails or username already taken
   */
  async updateProfile(data: UpdateProfileData): Promise<UserProfile> {
    const response = await api.patch<UserProfile>('/users/me', data);
    return response.data;
  },

  /**
   * Soft delete current user's account (sets isDeleted flag)
   * @throws Error if not authenticated
   */
  async deleteAccount(): Promise<void> {
    await api.delete('/users/me');
  },

  /**
   * Upload and set profile picture (max 5MB, resized to 400x400px)
   * @param file - Image file to upload
   * @returns Updated user profile with new profile picture URL
   * @throws Error if file too large or invalid format
   */
  async uploadProfilePicture(file: File): Promise<UserProfile> {
    const formData = new FormData();
    formData.append('file', file);

    const response = await api.post<UserProfile>('/users/me/profile-picture', formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    });
    return response.data;
  },
};
