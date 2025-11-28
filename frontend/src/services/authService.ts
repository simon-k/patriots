import api from './api';
import type { AuthResponse } from '@/types/user';

interface RegisterData {
  email: string;
  username: string;
  password: string;
}

interface LoginData {
  email: string;
  password: string;
}

export const authService = {
  async register(data: RegisterData): Promise<AuthResponse> {
    const response = await api.post<AuthResponse>('/auth/register', data);
    return response.data;
  },

  async login(data: LoginData): Promise<AuthResponse> {
    const response = await api.post<AuthResponse>('/auth/login', data);
    return response.data;
  },

  logout(): void {
    // Clear token from storage - this is handled by the auth store
    localStorage.removeItem('auth_token');
    localStorage.removeItem('auth_user');
  },

  async forgotPassword(email: string): Promise<void> {
    await api.post('/auth/forgot-password', { email });
  },

  async resetPassword(email: string, token: string, newPassword: string): Promise<void> {
    await api.post('/auth/reset-password', { email, token, newPassword });
  },
};
