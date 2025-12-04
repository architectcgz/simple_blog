import { ArticleStatus } from '@/constants/enums/articleStatus'
import { ContentType } from '@/constants/enums/contentType'

/**
 * 文章预览类型（用于列表展示）
 */
export interface ArticlePreview {
  uuid: string
  title: string
  category?: string | null
  categoryId?: string | null
  createTime: string
  publishTime?: string | null
  authorUuid?: string | null
  authorName?: string | null
  viewCount: number
  coverImage?: string | null
}

/**
 * 完整文章类型
 */
export interface Article {
  uuid: string
  title: string
  content: string
  contentType: ContentType
  category?: string | null
  categoryId?: string | null
  proposedCategoryName?: string | null
  status: ArticleStatus
  createTime: string
  updateTime?: string
  publishTime?: string | null
  createdAt?: string
  publishedAt?: string | null
  authorUuid?: string | null
  authorName?: string | null
  summary?: string
  viewCount: number
}

/**
 * 创建文章 DTO
 */
export interface CreateArticleDto {
  title: string
  content: string
  contentType: ContentType
  categoryId?: string
}

export { ContentType, ArticleStatus }