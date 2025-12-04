export interface Admin {
  id: string
  username: string
}

export interface AdminLoginDto {
  username: string
  password: string
}

export interface DashboardStats {
  totalArticles: number
  pendingArticles: number
  approvedArticles: number
  rejectedArticles: number
  totalCategories: number
}