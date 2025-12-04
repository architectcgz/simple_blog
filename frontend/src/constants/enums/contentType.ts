/**
 * 内容类型枚举
 */
export enum ContentType {
  Markdown = 'Markdown',
  Html = 'Html'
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
