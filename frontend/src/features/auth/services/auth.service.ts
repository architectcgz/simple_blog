import axiosInstance from '@/utils/axios.config'
import type { LoginParams, LoginResponse, AdminDto } from '../types/auth.types'
import type { LoginRequest, RegisterRequest, LoginResponse as UserLoginResponse, User } from '../types/user.types'
import type { Token } from '../types/token.types'

export function useAuthService() {
  // 管理员相关
  const login = async (params: LoginParams): Promise<LoginResponse> => {
    const response = await axiosInstance.post<AdminDto>('/api/auth/admin/login', params)
    return {
      id: response.data.id,
      username: response.data.username,
      email: response.data.email,
      token: response.data.token
    }
  }

  const logout = async (): Promise<void> => {
    await axiosInstance.post('/api/auth/admin/logout', {})
  }

  const getCurrentAdmin = async (): Promise<AdminDto> => {
    const response = await axiosInstance.get<AdminDto>('/api/admin/me')
    return response.data
  }

  // 普通用户相关
  const userLogin = async (data: LoginRequest): Promise<UserLoginResponse> => {
    const response = await axiosInstance.post('/api/user/login', data)
    return response.data
  }

  const userRegister = async (data: RegisterRequest): Promise<UserLoginResponse> => {
    const response = await axiosInstance.post('/api/user/register', data)
    return response.data
  }

  const getCurrentUser = async (): Promise<User> => {
    const response = await axiosInstance.get('/api/user/me')
    return response.data
  }

  const updateUser = async (id: number, data: { nickName?: string; bio?: string; avatarUrl?: string }): Promise<void> => {
    await axiosInstance.put(`/api/user/${id}`, data)
  }

  const refreshToken = async (token: string, refreshToken: string): Promise<Token> => {
    const response = await axiosInstance.post('/api/auth/refresh-token', {
      token,
      refreshToken
    })
    return response.data
  }

  return {
    // 管理员方法
    login,
    logout,
    getCurrentAdmin,
    // 普通用户方法
    userLogin,
    userRegister,
    getCurrentUser,
    updateUser,
    refreshToken
  }
}
