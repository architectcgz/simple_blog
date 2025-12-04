import axios, { type AxiosInstance, type AxiosRequestConfig } from 'axios'
import { useAuthStore } from '@/features/auth/stores/auth.store'
import { useRouter } from 'vue-router'

// ===== 全局状态管理（模块级别，确保所有组件共享） =====
// Token刷新状态标志 - 防止并发刷新
let isRefreshing = false
// Token刷新Promise - 用于等待正在进行的刷新（所有并发401请求都等待这个Promise）
let refreshingPromise: Promise<string> | null = null
// 登录过期通知显示状态 - 避免重复显示
let authExpiredNotificationShown = false
// 用于存储所有正在进行的请求，以便在用户被封禁时取消它们
const pendingRequests = new Set<AbortController>()
// 用于存储 signal 到 controller 的映射，方便在响应拦截器中查找和清理
const signalToController = new WeakMap<AbortSignal, AbortController>()

// 创建 axios 实例
const axiosInstance: AxiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || '',
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json'
  }
})

// 请求拦截器：自动添加 JWT token
axiosInstance.interceptors.request.use(
  (config) => {
    // 从 localStorage 获取 token
    const token = localStorage.getItem('token')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    
    // 为每个请求创建AbortController，用于在需要时取消请求
    if (!config.signal) {
      const abortController = new AbortController()
      config.signal = abortController.signal
      pendingRequests.add(abortController)
      signalToController.set(abortController.signal, abortController)
      
      // 请求完成后从Set中移除
      if (config.signal) {
        config.signal.addEventListener?.('abort', () => {
          pendingRequests.delete(abortController)
          signalToController.delete(abortController.signal)
        })
      }
    }
    
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)

// 响应拦截器：处理 401 未授权错误和token自动刷新
axiosInstance.interceptors.response.use(
  (response) => {
    // 请求成功完成，从pendingRequests中移除对应的AbortController
    const config = response.config
    if (config.signal && config.signal instanceof AbortSignal) {
      const controller = signalToController.get(config.signal)
      if (controller) {
        pendingRequests.delete(controller)
        signalToController.delete(config.signal)
      }
    }
    
    return response
  },
  async (error) => {
    const originalRequest = error.config

    // 请求完成（无论成功还是失败），从pendingRequests中移除对应的AbortController
    if (originalRequest?.signal && originalRequest.signal instanceof AbortSignal) {
      const controller = signalToController.get(originalRequest.signal)
      if (controller) {
        pendingRequests.delete(controller)
        signalToController.delete(originalRequest.signal)
      }
    }

    // 调试日志：查看错误对象结构（仅开发环境）
    if (import.meta.env.DEV) {
      console.log('错误拦截器捕获到错误:', {
        hasResponse: !!error.response,
        status: error.response?.status,
        data: error.response?.data,
        errorCode: error.code,
        errorMessage: error.message,
        url: originalRequest?.url,
        fullError: error
      })
    }

    // 处理401未授权错误
    if (error.response?.status === 401 && !originalRequest._retry) {
      // 标记请求已重试，避免无限循环
      originalRequest._retry = true
      
      const authStore = useAuthStore()
      
      // 检查用户是否已登录（是否有token）
      const tokenData = authStore.getToken()
      if (!tokenData || !tokenData.token) {
        // 用户未登录，跳转到登录页
        if (window.location.pathname !== '/admin/login' && window.location.pathname !== '/login') {
          window.location.href = '/login'
        }
        return Promise.reject(error)
      }

      // 检查是否为管理员（管理员不使用refreshToken，直接跳转登录）
      const isAdmin = window.location.pathname.startsWith('/admin')
      if (isAdmin || !tokenData.refreshToken) {
        if (import.meta.env.DEV) {
          console.log('管理员Token已过期，需要重新登录')
        }
        
        if (!authExpiredNotificationShown) {
          authExpiredNotificationShown = true
          authStore.clearAuthState()
          alert('登录已过期（12小时），请重新登录')
          
          if (window.location.pathname !== '/admin/login') {
            window.location.href = '/admin/login'
          }
          
          setTimeout(() => {
            authExpiredNotificationShown = false
          }, 1000)
        }
        return Promise.reject(error)
      }

      // 普通用户：如果正在刷新token，等待刷新完成后重试
      if (isRefreshing && refreshingPromise) {
        if (import.meta.env.DEV) {
          console.log('Token正在刷新中，当前请求加入队列等待...', originalRequest.url)
        }
        try {
          const newToken = await refreshingPromise
          originalRequest.headers.Authorization = `Bearer ${newToken}`
          return axiosInstance(originalRequest)
        } catch (err) {
          return Promise.reject(err)
        }
      }

      // 普通用户：检查refreshToken是否过期
      if (!tokenData.refreshToken || tokenData.refreshTokenExpires < new Date()) {
        if (import.meta.env.DEV) {
          console.log('RefreshToken已过期或不存在，需要重新登录')
        }
        
        // 只在还没有显示通知时才显示（立即设置标志，防止并发请求重复显示）
        if (!authExpiredNotificationShown) {
          authExpiredNotificationShown = true
          
          // 清除过期的token
          authStore.clearAuthState()
          
          alert('登录已过期，请重新登录')
          
          // 跳转到登录页
          if (window.location.pathname !== '/admin/login' && window.location.pathname !== '/login') {
            window.location.href = '/login'
          }
          
          // 重置标志
          setTimeout(() => {
            authExpiredNotificationShown = false
          }, 1000)
        }
        return Promise.reject(error)
      }

      // 普通用户：开始刷新token（只有第一个401请求会执行到这里）
      if (import.meta.env.DEV) {
        console.log('普通用户开始刷新Token...', originalRequest.url)
      }
      isRefreshing = true
      
      // 创建刷新Promise，供后续请求等待
      refreshingPromise = (async () => {
        try {
          // 尝试刷新token
          const newToken = await authStore.refreshToken(tokenData.token, tokenData.refreshToken)

          // 保存新token并更新登录状态
          authStore.saveToken(newToken)
          authStore.setUserLoggedIn(true)
          
          if (import.meta.env.DEV) {
            console.log('Token刷新成功')
          }
          return newToken.token
        } catch (refreshError) {
          if (import.meta.env.DEV) {
            console.error('Token刷新失败:', refreshError)
          }
          
          // 只在还没有显示通知时才显示（立即设置标志，防止并发请求重复显示）
          if (!authExpiredNotificationShown) {
            authExpiredNotificationShown = true
            
            // token刷新失败，清除本地认证状态并提示重新登录
            authStore.clearAuthState()
            
            alert('登录已过期，请重新登录')
            
            // 跳转到登录页
            if (window.location.pathname !== '/admin/login' && window.location.pathname !== '/login') {
              window.location.href = '/login'
            }
            
            // 重置标志
            setTimeout(() => {
              authExpiredNotificationShown = false
            }, 1000)
          }
          throw refreshError
        } finally {
          isRefreshing = false
          refreshingPromise = null
        }
      })()
      
      try {
        const newToken = await refreshingPromise
        originalRequest.headers.Authorization = `Bearer ${newToken}`
        return axiosInstance(originalRequest)
      } catch (refreshError) {
        return Promise.reject(refreshError)
      }
    }
    
    // 处理403禁止访问错误
    if (error.response?.status === 403) {
      console.error('权限不足:', error.response.data)
      alert('权限不足，无法访问此资源')
    }
    
    // 处理网络错误
    if (error.code === 'ECONNABORTED' || error.message?.includes('timeout')) {
      console.error('请求超时')
      alert('请求超时，请稍后重试')
      return Promise.reject(new Error('请求超时'))
    }

    if (!error.response) {
      console.error('网络错误')
      alert('无法连接服务器，请检查网络连接')
      return Promise.reject(new Error('网络错误'))
    }

    return Promise.reject(error)
  }
)

// 手动取消所有正在进行的请求（比如用户主动登出时）
export const cancelAllPendingRequests = (reason = '用户主动取消') => {
  if (import.meta.env.DEV) {
    console.log(`手动取消 ${pendingRequests.size} 个正在进行的请求: ${reason}`)
  }
  pendingRequests.forEach(controller => {
    controller.abort(reason)
  })
  pendingRequests.clear()
}

export default axiosInstance
