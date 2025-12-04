import { ArticleStatus } from '@/constants/enums/articleStatus'
import { ContentType } from '@/constants/enums/contentType'

/**
 * 管理员文章列表项
 */
export interface AdminArticleListItem {
  uuid: string
  title: string
  content: string  // 内容摘要（前50个字符）
  contentType: ContentType
  status: ArticleStatus
  category: string | null
  proposedCategoryName: string | null
  authorUuid: string | null
  authorName: string | null
  createTime: string
  updateTime: string
  publishTime: string | null
  viewCount: number
}

/**
 * 管理员文章列表响应
 */
export interface AdminArticleListResponse {
  data: AdminArticleListItem[]
  total: number
  page: number
  pageSize: number
}
