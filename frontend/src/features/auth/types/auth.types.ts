import type { Token } from './token.types'

export interface LoginParams {
  username: string
  password: string
}

export interface LoginResponse {
  id: number
  username: string
  email?: string
  token: string
}

export interface AdminDto {
  id: number
  username: string
  email?: string
  token: string
}
