import axiosInstance from '@/utils/axios.config'
import type { Admin, AdminLoginDto, DashboardStats } from '@/features/admin/types/admin.type'
import type { Article } from '@/features/post/types/article.type'
import type { AdminArticleListResponse } from '@/features/admin/types/adminArticle.type'
import { ArticleStatus } from '@/constants/enums/articleStatus'

export class AdminService {
  private static instance: AdminService

  static getInstance(): AdminService {
    if (!this.instance) {
      this.instance = new AdminService()
    }
    return this.instance
  }

  async login(credentials: AdminLoginDto): Promise<{ admin: Admin; token: string }> {
    const response = await axiosInstance.post('/api/auth/admin/login', credentials)
    
    // 存储token到localStorage（使用新的键名）
    if (response.data.token) {
      localStorage.setItem('token', response.data.token)
    }
    
    return response.data
  }

  logout(): void {
    // 清除新的 token 键名
    localStorage.removeItem('token')
    localStorage.removeItem('refreshToken')
  }

  async checkAuth(): Promise<Admin | null> {
    // 使用新的 token 键名
    const token = localStorage.getItem('token')
    if (!token) {
      return null
    }

    try {
      // 验证token有效性（拦截器会自动添加 token）
      const response = await axiosInstance.get('/api/admin/me')
      return response.data
    } catch {
      this.logout()
      return null
    }
  }

  async fetchPendingArticles(): Promise<Article[]> {
    const response = await axiosInstance.get('/api/admin/articles', {
      params: { status: 'pending' }
    })
    // 后端返回的是 { data: [...], total, page, pageSize, totalPages }
    return response.data.data || []
  }

  async fetchAllArticles(params?: {
    page?: number
    pageSize?: number
    status?: ArticleStatus
    category?: string
    search?: string
  }): Promise<AdminArticleListResponse> {
    const response = await axiosInstance.get('/api/admin/articles', { params })
    return response.data
  }

  async fetchDashboardStats(): Promise<DashboardStats> {
    const response = await axiosInstance.get('/api/admin/dashboard')
    return response.data
  }

  async deleteArticle(id: string): Promise<void> {
    await axiosInstance.delete(`/api/admin/articles/${id}`)
  }

  async getArticleById(uuid: string): Promise<Article> {
    const response = await axiosInstance.get(`/api/admin/articles/${uuid}`)
    return response.data
  }

  async approveArticle(uuid: string, categoryId?: number): Promise<void> {
    await axiosInstance.put(`/api/admin/articles/${uuid}/approve`, { categoryId })
  }

  async rejectArticle(uuid: string): Promise<void> {
    await axiosInstance.put(`/api/admin/articles/${uuid}/reject`)
  }
}

export const adminService = AdminService.getInstance()
