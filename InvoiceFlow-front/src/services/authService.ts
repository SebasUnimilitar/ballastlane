import axios from 'axios'
import type { AxiosInstance } from 'axios'

// Tipos
export interface LoginRequest {
  email: string
  password: string
}

export interface RegisterRequest {
  email: string
  password: string
  firstName: string
  lastName: string
}

export interface AuthResponse {
  token: string
  email: string
  role: string
  expiresAt: string
}

export interface User {
  email: string
  role: string
}

// Crear instancia de axios
const createApiClient = (): AxiosInstance => {
  const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5268'

  return axios.create({
    baseURL: API_BASE_URL,
    headers: {
      'Content-Type': 'application/json',
    },
  })
}

// Servicio
export const authService = {
  login: async (payload: LoginRequest): Promise<AuthResponse> => {
    const apiClient = createApiClient()
    const response = await apiClient.post<AuthResponse>('/api/auth/login', payload)
    return response.data
  },

  register: async (payload: RegisterRequest): Promise<AuthResponse> => {
    const apiClient = createApiClient()
    const response = await apiClient.post<AuthResponse>('/api/auth/register', payload)
    return response.data
  },

  getToken: (): string | null => {
    return localStorage.getItem('authToken')
  },

  setToken: (token: string, expiresAt: string): void => {
    localStorage.setItem('authToken', token)
    localStorage.setItem('tokenExpiresAt', expiresAt)
  },

  clearToken: (): void => {
    localStorage.removeItem('authToken')
    localStorage.removeItem('tokenExpiresAt')
    localStorage.removeItem('user')
  },

  getUser: (): User | null => {
    const user = localStorage.getItem('user')
    return user ? JSON.parse(user) : null
  },

  setUser: (user: User): void => {
    localStorage.setItem('user', JSON.stringify(user))
  },

  isAuthenticated: (): boolean => {
    return !!localStorage.getItem('authToken')
  },
}
