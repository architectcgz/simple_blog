/**
 * 管理员分类类型
 * 包含后端 CategoryResponse 的所有字段
 */
export interface AdminCategory {
  uuid: string
  name: string
  description?: string
  parentUuid?: string
  parentName?: string
  isActive: boolean
  articleCount: number
  createdAt: string
}

/**
 * 创建分类 DTO
 */
export interface CreateCategoryDto {
  name: string
  description?: string
  parentId?: number
}

/**
 * 更新分类 DTO
 */
export interface UpdateCategoryDto {
  name: string
  description?: string
  parentId?: number
}
