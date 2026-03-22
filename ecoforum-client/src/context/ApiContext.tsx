import React, { createContext, useContext, ReactNode } from 'react';
import axios, { AxiosInstance, InternalAxiosRequestConfig } from 'axios';
import { useAuth } from './AuthContext';

interface ApiContextType {
  api: AxiosInstance;
}

const ApiContext = createContext<ApiContextType | undefined>(undefined);

interface ApiProviderProps {
  children: ReactNode;
}

const API_BASE_URL = 'http://localhost:5251/api';

export const ApiProvider: React.FC<ApiProviderProps> = ({ children }) => {
  const { token, logout } = useAuth();

  const api = axios.create({
    baseURL: API_BASE_URL,
    headers: {
      'Content-Type': 'application/json',
    },
  });

  // Request interceptor - add auth token
  api.interceptors.request.use(
    (config) => {
      if (token) {
        config.headers.set('Authorization', `Bearer ${token}`);
      }
      return config;
    },
    (error) => {
      return Promise.reject(error);
    }
  );

  // Response interceptor - handle auth errors
  api.interceptors.response.use(
    (response) => response,
    (error) => {
      if (error.response?.status === 401) {
        // Token expired or invalid
        logout();
        // TODO: Redirect to login page
        window.location.href = '/login';
      }
      return Promise.reject(error);
    }
  );

  const value: ApiContextType = {
    api,
  };

  return <ApiContext.Provider value={value}>{children}</ApiContext.Provider>;
};

export const useApi = (): AxiosInstance => {
  const context = useContext(ApiContext);
  if (context === undefined) {
    throw new Error('useApi must be used within an ApiProvider');
  }
  return context.api;
};
