export interface Category {
  uuid: string
  name: string
  description?: string
  parentUuid?: string
  parentName?: string
  isActive: boolean
  articleCount: number
  createdAt: string
}