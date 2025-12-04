import axiosInstance from '@/utils/axios.config'
import type { Category } from '@/features/post/types/category.type'

export class CategoryService {
  private static instance: CategoryService

  static getInstance(): CategoryService {
    if (!this.instance) {
      this.instance = new CategoryService()
    }
    return this.instance
  }

  async fetchCategories(): Promise<Category[]> {
    try {
      const response = await axiosInstance.get('/api/categories')
      return response.data
    } catch {
      return []
    }
  }

  async createCategory(name: string, description?: string): Promise<Category> {
    const response = await axiosInstance.post('/api/admin/categories', { name, description })
    return response.data
  }

  async updateCategory(uuid: string, name: string, description?: string): Promise<void> {
    await axiosInstance.put(`/api/admin/categories/${uuid}`, { name, description })
  }

  async deleteCategory(uuid: string): Promise<void> {
    await axiosInstance.delete(`/api/admin/categories/${uuid}`)
  }

  async toggleCategoryStatus(uuid: string): Promise<void> {
    await axiosInstance.put(`/api/admin/categories/${uuid}/toggle`)
  }
}

export const categoryService = CategoryService.getInstance()
