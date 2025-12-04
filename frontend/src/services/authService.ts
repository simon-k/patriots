import api from './api';
import type { AuthResponse } from '@/types/user';

/**
 * Registration data for creating a new user account
 */
interface RegisterData {
  email: string;
  username: string;
  password: string;
}

/**
 * Login credentials for authentication
 */
interface LoginData {
  email: string;
  password: string;
}

/**
 * Authentication service for user registration, login, logout, and password reset operations
 */
export const authService = {
  /**
   * Register a new user account
   * @param data - Registration data including email, username, and password
   * @returns Authentication response with user info and JWT token
   * @throws Error if email or username already exists, or validation fails
   */
  async register(data: RegisterData): Promise<AuthResponse> {
    const response = await api.post<AuthResponse>('/auth/register', data);
    return response.data;
  },

  /**
   * Authenticate user with email and password
   * @param data - Login credentials (email and password)
   * @returns Authentication response with user info and JWT token
   * @throws Error if credentials are invalid
   */
  async login(data: LoginData): Promise<AuthResponse> {
    const response = await api.post<AuthResponse>('/auth/login', data);
    return response.data;
  },

  /**
   * Logout current user by clearing local storage tokens
   * Note: Actual token/user clearing is handled by the auth store
   */
  logout(): void {
    // Clear token from storage - this is handled by the auth store
    localStorage.removeItem('auth_token');
    localStorage.removeItem('auth_user');
  },

  /**
   * Initiate password reset process by sending reset email
   * @param email - Email address of the account to reset
   * @throws Error if email not found
   */
  async forgotPassword(email: string): Promise<void> {
    await api.post('/auth/forgot-password', { email });
  },

  /**
   * Reset user password using valid reset token
   * @param email - Email address of the account
   * @param token - Password reset token from email
   * @param newPassword - New password (min 8 characters)
   * @throws Error if token is invalid or expired
   */
  async resetPassword(email: string, token: string, newPassword: string): Promise<void> {
    await api.post('/auth/reset-password', { email, token, newPassword });
  },
};
