<template>
  <div class="min-h-screen bg-gray-50">
    <AdminNavBar />
    
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <!-- 页面标题 -->
      <div class="mb-8">
        <h1 class="text-3xl font-bold text-gray-900 mb-2">管理仪表板</h1>
        <p class="text-gray-600">博客系统概览</p>
      </div>

      <!-- 统计卡片 -->
      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
        <div class="bg-white rounded-lg shadow p-6">
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <font-awesome-icon icon="file-lines" class="h-8 w-8 text-blue-500" />
            </div>
            <div class="ml-4">
              <p class="text-sm font-medium text-gray-500">总文章数</p>
              <p class="text-2xl font-semibold text-gray-900">{{ stats.totalArticles }}</p>
            </div>
          </div>
        </div>
        
        <div class="bg-white rounded-lg shadow p-6">
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <font-awesome-icon icon="clock" class="h-8 w-8 text-yellow-500" />
            </div>
            <div class="ml-4">
              <p class="text-sm font-medium text-gray-500">待审核</p>
              <p class="text-2xl font-semibold text-gray-900">{{ stats.pendingArticles }}</p>
            </div>
          </div>
        </div>
        
        <div class="bg-white rounded-lg shadow p-6">
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <font-awesome-icon icon="file-lines" class="h-8 w-8 text-green-500" />
            </div>
            <div class="ml-4">
              <p class="text-sm font-medium text-gray-500">已通过</p>
              <p class="text-2xl font-semibold text-gray-900">{{ stats.approvedArticles }}</p>
            </div>
          </div>
        </div>
        
        <div class="bg-white rounded-lg shadow p-6">
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <font-awesome-icon icon="tags" class="h-8 w-8 text-purple-500" />
            </div>
            <div class="ml-4">
              <p class="text-sm font-medium text-gray-500">分类数</p>
              <p class="text-2xl font-semibold text-gray-900">{{ stats.totalCategories }}</p>
            </div>
          </div>
        </div>
      </div>

      <!-- 快速操作 -->
      <div class="bg-white rounded-lg shadow p-6 mb-8">
        <h3 class="text-lg font-medium text-gray-900 mb-4">快速操作</h3>
        <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
          <router-link
            to="/admin/review"
            class="flex items-center justify-center p-4 border-2 border-dashed border-gray-300 rounded-lg hover:border-blue-500 hover:bg-blue-50 transition-colors"
          >
            <div class="text-center">
              <font-awesome-icon icon="clock" class="h-8 w-8 text-blue-500 mx-auto mb-2" />
              <span class="text-sm font-medium text-gray-900">审核文章</span>
            </div>
          </router-link>
          
          <router-link
            to="/admin/articles"
            class="flex items-center justify-center p-4 border-2 border-dashed border-gray-300 rounded-lg hover:border-green-500 hover:bg-green-50 transition-colors"
          >
            <div class="text-center">
              <font-awesome-icon icon="file-lines" class="h-8 w-8 text-green-500 mx-auto mb-2" />
              <span class="text-sm font-medium text-gray-900">管理文章</span>
            </div>
          </router-link>
          
          <router-link
            to="/admin/categories"
            class="flex items-center justify-center p-4 border-2 border-dashed border-gray-300 rounded-lg hover:border-purple-500 hover:bg-purple-50 transition-colors"
          >
            <div class="text-center">
              <font-awesome-icon icon="tags" class="h-8 w-8 text-purple-500 mx-auto mb-2" />
              <span class="text-sm font-medium text-gray-900">管理分类</span>
            </div>
          </router-link>
        </div>
      </div>

      <!-- 最近文章 -->
      <div class="bg-white rounded-lg shadow p-6">
        <h3 class="text-lg font-medium text-gray-900 mb-4">最近文章</h3>
        <div v-if="recentArticles.length === 0" class="text-center py-8">
          <p class="text-gray-500">暂无文章</p>
        </div>
        <div v-else class="space-y-4">
          <div
            v-for="article in recentArticles"
            :key="article.uuid"
            class="flex items-center justify-between p-4 border border-gray-200 rounded-lg hover:bg-gray-50 transition-colors"
          >
            <div class="flex-1">
              <h4 class="font-medium text-gray-900">{{ article.title }}</h4>
              <div class="flex items-center space-x-4 text-sm text-gray-500 mt-1">
                <span>{{ article.category }}</span>
                <span>{{ formatDate(article.createTime) }}</span>
                <span
                  class="px-2 py-1 text-xs rounded-full"
                  :class="getStatusClass(article.status)"
                >
                  {{ getStatusText(article.status) }}
                </span>
              </div>
            </div>
            <div class="flex items-center space-x-2">
              <button
                @click="viewArticle(article)"
                class="text-blue-600 hover:text-blue-800 text-sm"
              >
                查看
              </button>
              <button
                v-if="article.status === ArticleStatus.Pending"
                @click="approveArticle(article)"
                class="text-green-600 hover:text-green-800 text-sm"
              >
                通过
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { formatDate } from '@/utils/dateFormatter'
import AdminNavBar from '@/features/admin/components/AdminNavBar.vue'
import { adminService } from '@/features/admin/services/admin.service'
import { useAuthStore } from '@/features/auth/stores/auth.store'
import { articleService } from '@/features/post/services/article.service'
import { ArticleStatus, type Article } from '@/features/post/types/article.type'

const router = useRouter()
const isAuthenticated = ref(false)

const stats = ref({
  totalArticles: 0,
  pendingArticles: 0,
  approvedArticles: 0,
  rejectedArticles: 0,
  totalCategories: 0
})

const recentArticles = ref<Article[]>([])

const loadDashboardData = async () => {
  try {
    // 获取统计数据
    const dashboardData = await adminService.fetchDashboardStats()
    stats.value = dashboardData
    
    // 获取最近文章
    const articlesData = await adminService.fetchAllArticles({
      page: 1,
      pageSize: 5
    })
    recentArticles.value = articlesData.data || []
  } catch (error) {
    console.error('Failed to load dashboard data:', error)
  }
}

const viewArticle = (article: Article) => {
  window.open(`/admin-preview/${article.uuid}`, '_blank')
}

const approveArticle = async (article: Article) => {
  if (confirm(`确定要通过文章 "${article.title}" 吗？`)) {
    try {
      await articleService.reviewArticle(article.uuid, 'approved')
      await loadDashboardData()
      alert('文章已通过审核')
    } catch (error) {
      console.error('Failed to approve article:', error)
      alert('操作失败，请重试')
    }
  }
}

const getStatusClass = (status: string) => {
  switch (status) {
    case 'pending':
      return 'bg-yellow-100 text-yellow-800'
    case 'approved':
      return 'bg-green-100 text-green-800'
    case 'rejected':
      return 'bg-red-100 text-red-800'
    case 'published':
      return 'bg-blue-100 text-blue-800'
    default:
      return 'bg-gray-100 text-gray-800'
  }
}

const getStatusText = (status: string) => {
  switch (status) {
    case 'pending':
      return '待审核'
    case 'approved':
      return '已通过'
    case 'rejected':
      return '已拒绝'
    case 'published':
      return '已发布'
    default:
      return '未知'
  }
}

onMounted(async () => {
  const authStore = useAuthStore()
  // 检查是否已登录
  if (!authStore.hasLoggedIn()) {
    router.push('/admin/login?redirect=/admin')
    return
  }
  isAuthenticated.value = true
  await loadDashboardData()
})
</script>
