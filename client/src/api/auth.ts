import api from './client'

export interface AuthResponse {
  token: string
  username: string
}

export const register = (username: string, password: string) =>
  api.post<AuthResponse>('/auth/register', { username, password }).then((r) => r.data)

export const login = (username: string, password: string) =>
  api.post<AuthResponse>('/auth/login', { username, password }).then((r) => r.data)
