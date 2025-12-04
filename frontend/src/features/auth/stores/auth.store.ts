import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import type { Token } from '../types/token.types'
import type { LoginParams, LoginResponse } from '../types/auth.types'
import type { User } from '../types/user.types'
import { useAuthService } from '../services/auth.service'

export const useAuthStore = defineStore('authStore', () => {
  const isLoggedIn = ref<boolean>(false)
  const token = ref<Token | null>(null)
  const currentUser = ref<User | null>(null)
  const authService = useAuthService()

  // 计算属性：用户名
  const username = computed(() => {
    return currentUser.value?.username || currentUser.value?.nickName || '用户'
  })

  // 计算属性：是否为管理员
  const isAdmin = computed(() => {
    if (!token.value?.token) {
      console.log('[isAdmin] No token')
      return false
    }
    try {
      // 解析 JWT token（格式：header.payload.signature）
      const parts = token.value.token.split('.')
      if (parts.length !== 3 || !parts[1]) {
        console.log('[isAdmin] Invalid token format')
        return false
      }
      
      // 使用支持 Unicode 的 Base64 解码
      const base64 = parts[1].replace(/-/g, '+').replace(/_/g, '/')
      const jsonPayload = decodeURIComponent(
        atob(base64)
          .split('')
          .map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
          .join('')
      )
      const decodedPayload = JSON.parse(jsonPayload)
      
      // JWT 中的 role claim（优先检查长格式，因为.NET默认使用长格式）
      const role = decodedPayload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || 
                   decodedPayload.role
      console.log('[isAdmin] Role:', role, 'Is Admin:', role === 'Admin')
      return role === 'Admin'
    } catch (e) {
      console.error('[isAdmin] Parse error:', e)
      return false
    }
  })

  // 初始化：从 localStorage 加载 token 和用户信息
  const initAuth = () => {
    const savedToken = localStorage.getItem('token')
    const savedRefreshToken = localStorage.getItem('refreshToken')
    const savedRefreshTokenExpires = localStorage.getItem('refreshTokenExpires')
    
    // 如果有 token，就认为已登录
    if (savedToken) {
      token.value = {
        token: savedToken,
        refreshToken: savedRefreshToken || '',
        refreshTokenExpires: savedRefreshTokenExpires 
          ? new Date(savedRefreshTokenExpires) 
          : new Date(Date.now() + 12 * 60 * 60 * 1000) // 默认12小时
      }
      isLoggedIn.value = true
    }

    const userStr = localStorage.getItem('currentUser')
    if (userStr) {
      try {
        currentUser.value = JSON.parse(userStr)
      } catch {
        currentUser.value = null
      }
    }
  }

  const setUserLoggedIn = (state: boolean) => {
    isLoggedIn.value = state
  }

  const saveToken = (tokenData: Token) => {
    token.value = tokenData
    // 保存到 localStorage
    localStorage.setItem('token', tokenData.token)
    localStorage.setItem('refreshToken', tokenData.refreshToken)
    localStorage.setItem('refreshTokenExpires', tokenData.refreshTokenExpires.toISOString())
  }

  const getToken = (): Token | null => {
    return token.value
  }

  const login = async (params: LoginParams): Promise<LoginResponse> => {
    const result = await authService.login(params)
    
    // 管理员登录：不返回refreshToken，使用固定12小时过期
    // Token过期后需要重新登录，不支持自动刷新
    token.value = { 
      token: result.token,
      refreshToken: '', // 管理员不使用refreshToken
      refreshTokenExpires: new Date(Date.now() + 12 * 60 * 60 * 1000) // 12小时后过期
    }
    localStorage.setItem('token', result.token)
    
    isLoggedIn.value = true
    
    // 清除普通用户信息（如果有）
    currentUser.value = null
    localStorage.removeItem('currentUser')
    
    return result
  }

  const logout = async () => {
    try {
      await authService.logout()
    } finally {
      // 清除状态
      token.value = null
      isLoggedIn.value = false
      
      // 清除 localStorage
      localStorage.removeItem('token')
      localStorage.removeItem('refreshToken')
    }
  }

  const clearAuthState = () => {
    token.value = null
    currentUser.value = null
    isLoggedIn.value = false
    localStorage.removeItem('token')
    localStorage.removeItem('refreshToken')
    localStorage.removeItem('refreshTokenExpires')
    localStorage.removeItem('currentUser')
  }

  // 保存用户登录信息（用于用户注册/登录）
  const saveUserAuth = (authToken: string, user: User, refreshTokenStr?: string, refreshTokenExpires?: Date) => {
    token.value = {
      token: authToken,
      refreshToken: refreshTokenStr || '',
      refreshTokenExpires: refreshTokenExpires || new Date(Date.now() + 7 * 24 * 60 * 60 * 1000)
    }
    currentUser.value = user
    isLoggedIn.value = true
    localStorage.setItem('token', authToken)
    if (refreshTokenStr) {
      localStorage.setItem('refreshToken', refreshTokenStr)
    }
    if (refreshTokenExpires) {
      localStorage.setItem('refreshTokenExpires', refreshTokenExpires.toISOString())
    }
    localStorage.setItem('currentUser', JSON.stringify(user))
  }

  // 更新用户信息
  const updateUser = (user: Partial<User>) => {
    if (currentUser.value) {
      currentUser.value = { ...currentUser.value, ...user }
      localStorage.setItem('currentUser', JSON.stringify(currentUser.value))
    }
  }

  const refreshToken = async (tokenStr: string, refreshTokenStr: string): Promise<Token> => {
    return await authService.refreshToken(tokenStr, refreshTokenStr)
  }

  // 检查是否已登录（检查token是否存在）
  const hasLoggedIn = (): boolean => {
    const savedToken = localStorage.getItem('token')
    return !!savedToken
  }

  return {
    isLoggedIn,
    token,
    currentUser,
    username,
    isAdmin,
    initAuth,
    setUserLoggedIn,
    saveToken,
    getToken,
    login,
    logout,
    clearAuthState,
    saveUserAuth,
    updateUser,
    refreshToken,
    hasLoggedIn
  }
})
