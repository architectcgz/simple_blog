import axiosInstance from '@/utils/axios.config'
import type { Article, CreateArticleDto } from '@/features/post/types/article.type'

export class ArticleService {
  private static instance: ArticleService

  static getInstance(): ArticleService {
    if (!this.instance) {
      this.instance = new ArticleService()
    }
    return this.instance
  }

  async fetchArticles(params?: {
    category?: string
    categoryUuid?: string
    page?: number
    pageSize?: number
    search?: string
    status?: string
  }): Promise<{
    data: Article[]
    total: number
    page: number
    pageSize: number
  }> {
    try {
      const response = await axiosInstance.get('/api/articles', { params })
      return response.data
    } catch {
      return {
        data: [],
        total: 0,
        page: params?.page ?? 1,
        pageSize: params?.pageSize ?? 10,
      }
    }
  }

  async fetchArticleById(id: string): Promise<Article> {
    // 只调用公开接口（只返回已审核通过的文章）
    // 管理员预览请使用 /admin-preview/:id 路由，该路由会调用 adminService.getArticleById
    const response = await axiosInstance.get(`/api/articles/${id}`)
    return response.data
  }

  async incrementViewCount(uuid: string): Promise<void> {
    try {
      await axiosInstance.post(`/api/articles/${uuid}/view`)
    } catch (error) {
      // 静默失败，不影响用户体验
      console.warn('增加阅读量失败:', error)
    }
  }

  async createArticle(articleData: CreateArticleDto): Promise<Article> {
    const response = await axiosInstance.post('/api/articles', articleData)
    return response.data
  }

  async reviewArticle(id: string, status: 'approved' | 'rejected', category?: string): Promise<void> {
    if (status === 'approved') {
      await axiosInstance.put(`/api/admin/articles/${id}/approve`, { categoryId: category })
    } else {
      await axiosInstance.put(`/api/admin/articles/${id}/reject`)
    }
  }

  calculateReadTime(content: string): number {
    const wordsPerMinute = 200
    const words = content.split(/\s+/).length
    return Math.ceil(words / wordsPerMinute)
  }
}

export const articleService = ArticleService.getInstance()
