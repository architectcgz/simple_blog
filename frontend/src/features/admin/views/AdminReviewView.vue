<template>
  <div class="min-h-screen bg-gray-50">
    <AdminNavBar />
    
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <!-- 页面标题 -->
      <div class="mb-8">
        <h1 class="text-3xl font-bold text-gray-900 mb-2">文章审核</h1>
        <p class="text-gray-600">审核待发布的文章</p>
      </div>

      <!-- 统计信息 -->
      <div class="bg-white rounded-lg shadow p-6 mb-6">
        <div class="flex flex-wrap items-center gap-8">
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <font-awesome-icon icon="clock" class="h-6 w-6 text-yellow-500" />
            </div>
            <div class="ml-3">
              <p class="text-xs font-medium text-gray-500">待审核</p>
              <p class="text-2xl font-bold text-gray-900">{{ pendingCount }}</p>
            </div>
          </div>
          
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <font-awesome-icon icon="check-circle" class="h-6 w-6 text-green-500" />
            </div>
            <div class="ml-3">
              <p class="text-xs font-medium text-gray-500">已通过</p>
              <p class="text-2xl font-bold text-gray-900">{{ approvedCount }}</p>
            </div>
          </div>
          
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <font-awesome-icon icon="times-circle" class="h-6 w-6 text-red-500" />
            </div>
            <div class="ml-3">
              <p class="text-xs font-medium text-gray-500">已拒绝</p>
              <p class="text-2xl font-bold text-gray-900">{{ rejectedCount }}</p>
            </div>
          </div>
        </div>
      </div>

      <!-- 加载状态 -->
      <div v-if="loading" class="text-center py-12">
        <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600 mx-auto mb-4"></div>
        <p class="text-gray-600">加载中...</p>
      </div>

      <!-- 文章列表 -->
      <div v-else class="bg-white rounded-lg shadow overflow-hidden">
        <div class="px-6 py-4 border-b border-gray-200">
          <h3 class="text-lg font-medium text-gray-900">待审核文章</h3>
        </div>
        
        <div v-if="articles.length === 0" class="text-center py-12">
          <div class="text-gray-400 mb-4">
            <svg class="w-16 h-16 mx-auto" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path>
            </svg>
          </div>
          <h3 class="text-lg font-medium text-gray-900 mb-2">暂无待审核文章</h3>
          <p class="text-gray-600">所有文章都已审核完成！</p>
        </div>
        
        <div v-else class="divide-y divide-gray-200">
          <div
            v-for="article in articles"
            :key="article.uuid"
            class="p-6 hover:bg-gray-50 transition-colors"
          >
            <div class="flex items-start justify-between">
              <div class="flex-1">
                <h4 class="text-lg font-medium text-gray-900 mb-2">
                  {{ article.title }}
                </h4>
                <div class="flex items-center space-x-4 text-sm text-gray-500 mb-3">
                  <span>分类: {{ article.category }}</span>
                  <span>提交时间: {{ formatDate(article.createTime) }}</span>
                </div>
                <p class="text-gray-600 line-clamp-3">
                  {{ extractSummary(article.content) }}
                </p>
              </div>
              
              <div class="flex items-center space-x-2 ml-4">
                <button
                  @click="viewArticle(article)"
                  class="px-3 py-1 text-sm text-blue-600 hover:text-blue-800 transition-colors"
                >
                  查看
                </button>
                <button
                  @click="approveArticle(article)"
                  class="px-3 py-1 text-sm bg-green-100 text-green-800 rounded hover:bg-green-200 transition-colors"
                >
                  通过
                </button>
                <button
                  @click="rejectArticle(article)"
                  class="px-3 py-1 text-sm bg-red-100 text-red-800 rounded hover:bg-red-200 transition-colors"
                >
                  拒绝
                </button>
              </div>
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
import { adminService } from '@/features/admin/services/admin.service'
import { articleService } from '@/features/post/services/article.service'
import { useAuthStore } from '@/features/auth/stores/auth.store'
import { formatDate } from '@/utils/dateFormatter'
import AdminNavBar from '@/features/admin/components/AdminNavBar.vue'
// import ArticlePreviewModal from '@/features/admin/components/ArticlePreviewModal.vue'
import type { Article } from '@/features/post/types/article.type'

const router = useRouter()
const authStore = useAuthStore()
const isAuthenticated = ref(false)

const articles = ref<Article[]>([])
const loading = ref(false)
const pendingCount = ref(0)
const approvedCount = ref(0)
const rejectedCount = ref(0)

// Modal 状态
const showPreviewModal = ref(false)
const selectedArticleId = ref<string | null>(null)

const loadPendingArticles = async () => {
  loading.value = true
  try {
    const data = await adminService.fetchPendingArticles()
    articles.value = data || []
    
    // 获取统计信息
    const stats = await adminService.fetchDashboardStats()
    pendingCount.value = stats.pendingArticles
    approvedCount.value = stats.approvedArticles
    rejectedCount.value = stats.rejectedArticles
  } catch (error) {
    console.error('Failed to load pending articles:', error)
  } finally {
    loading.value = false
  }
}

const viewArticle = (article: Article) => {
  // 打开预览 Modal
  selectedArticleId.value = article.uuid
  showPreviewModal.value = true
}

const closePreviewModal = () => {
  showPreviewModal.value = false
  selectedArticleId.value = null
}

const approveArticle = async (article: Article) => {
  try {
    await articleService.reviewArticle(article.uuid, 'approved')
    closePreviewModal()
    await loadPendingArticles()
    alert('文章已通过审核')
  } catch (error) {
    console.error('Failed to approve article:', error)
    alert('审核失败')
  }
}

const rejectArticle = async (article: Article) => {
  try {
    await articleService.reviewArticle(article.uuid, 'rejected')
    closePreviewModal()
    await loadPendingArticles()
    alert('文章已拒绝')
  } catch (error) {
    console.error('Failed to reject article:', error)
    alert('拒绝失败')
  }
}

const extractSummary = (content: string): string => {
  const plainText = content
    .replace(/<[^>]*>/g, '')
    .replace(/[#*`~\[\]()]/g, '')
    .replace(/\n+/g, ' ')
    .trim()
  
  return plainText.length > 200 ? plainText.substring(0, 200) + '...' : plainText
}

onMounted(async () => {
  const authStore = useAuthStore()
  // 检查是否已登录
  if (!authStore.hasLoggedIn()) {
    router.push('/admin/login?redirect=/admin/review')
    return
  }
  isAuthenticated.value = true
  await loadPendingArticles()
})
</script>

<style scoped>
.line-clamp-3 {
  display: -webkit-box;
  -webkit-line-clamp: 3;
  line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
</style>
