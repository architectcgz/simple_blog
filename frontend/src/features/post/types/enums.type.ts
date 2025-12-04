/**
 * 内容类型枚举
 */
export enum ContentType {
  Markdown = 'Markdown',
  Html = 'Html'
}

/**
 * 文章状态枚举
 */
export enum ArticleStatus {
  Pending = 'Pending',      // 待审核
  Approved = 'Approved',    // 已通过
  Rejected = 'Rejected',    // 已拒绝
  Published = 'Published'   // 已发布（可能后续会用到）
}

/**
 * 内容类型辅助函数
 */
export const ContentTypeHelper = {
  /**
   * 获取内容类型的显示名称
   */
  getDisplayName(type: ContentType): string {
    const map: Record<ContentType, string> = {
      [ContentType.Markdown]: 'Markdown',
      [ContentType.Html]: 'HTML'
    }
    return map[type] || type
  },

  /**
   * 从字符串转换为枚举
   */
  fromString(value: string): ContentType {
    const normalized = value.toLowerCase()
    if (normalized === 'markdown') return ContentType.Markdown
    if (normalized === 'html') return ContentType.Html
    return ContentType.Markdown // 默认值
  }
}

/**
 * 文章状态辅助函数
 */
export const ArticleStatusHelper = {
  /**
   * 获取状态的显示名称
   */
  getDisplayName(status: ArticleStatus): string {
    const map: Record<ArticleStatus, string> = {
      [ArticleStatus.Pending]: '待审核',
      [ArticleStatus.Approved]: '已通过',
      [ArticleStatus.Rejected]: '已拒绝',
      [ArticleStatus.Published]: '已发布'
    }
    return map[status] || status
  },

  /**
   * 获取状态的颜色类名
   */
  getColorClass(status: ArticleStatus): string {
    const map: Record<ArticleStatus, string> = {
      [ArticleStatus.Pending]: 'bg-yellow-100 text-yellow-800',
      [ArticleStatus.Approved]: 'bg-green-100 text-green-800',
      [ArticleStatus.Rejected]: 'bg-red-100 text-red-800',
      [ArticleStatus.Published]: 'bg-blue-100 text-blue-800'
    }
    return map[status] || 'bg-gray-100 text-gray-800'
  },

  /**
   * 从字符串转换为枚举
   */
  fromString(value: string): ArticleStatus {
    const normalized = value.toLowerCase()
    if (normalized === 'pending') return ArticleStatus.Pending
    if (normalized === 'approved') return ArticleStatus.Approved
    if (normalized === 'rejected') return ArticleStatus.Rejected
    if (normalized === 'published') return ArticleStatus.Published
    return ArticleStatus.Pending // 默认值
  }
}
