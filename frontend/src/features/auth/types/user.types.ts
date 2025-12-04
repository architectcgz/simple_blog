export interface User {
  id: number
  username: string
  email: string
  nickName?: string
  avatarUrl?: string
  bio?: string
}

export interface LoginRequest {
  email: string
  password: string
}

export interface RegisterRequest {
  email: string
  password: string
  nickName?: string
}

export interface LoginResponse {
  token: string
  user: User
}
