import { AxiosInstance } from 'axios';
import { LoginRequest, RegisterRequest, AuthResponse, CurrentUserResponse } from '../types/auth';

export class AuthService {
  constructor(private api: AxiosInstance) {}

  async login(credentials: LoginRequest): Promise<AuthResponse> {
    console.log('AuthService.login called with:', credentials);
    try {
      const response = await this.api.post<AuthResponse>('/auth/login', credentials);
      console.log('AuthService.login response:', response.data);
      return response.data;
    } catch (error) {
      console.error('AuthService.login error:', error);
      throw error;
    }
  }

  async register(userData: RegisterRequest): Promise<{ message: string; user: any }> {
    console.log('AuthService.register called with:', userData);
    try {
      const response = await this.api.post('/auth/register', userData);
      console.log('AuthService.register response:', response.data);
      return response.data;
    } catch (error) {
      console.error('AuthService.register error:', error);
      throw error;
    }
  }

  async getCurrentUser(): Promise<CurrentUserResponse> {
    const response = await this.api.get<CurrentUserResponse>('/auth/current-user');
    return response.data;
  }

  async logout(): Promise<{ message: string }> {
    const response = await this.api.post<{ message: string }>('/auth/logout');
    return response.data;
  }
}
