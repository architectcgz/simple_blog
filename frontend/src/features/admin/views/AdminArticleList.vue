<template>
  <div class="min-h-screen bg-gray-50">
    <AdminNavBar />
    
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <!-- 页面标题 -->
      <div class="mb-8">
        <h1 class="text-3xl font-bold text-gray-900 mb-2">文章管理</h1>
        <p class="text-gray-600">管理所有文章</p>
      </div>

      <!-- 筛选和搜索 -->
      <div class="bg-white rounded-lg shadow mb-6 p-6">
        <div class="grid grid-cols-1 md:grid-cols-4 gap-4">
          <div>
            <label for="status" class="block text-sm font-medium text-gray-700 mb-2">状态</label>
            <select
              id="status"
              v-model="filters.status"
              class="w-full px-3 py-2 border border-gray-300 rounded-md focus:ring-blue-500 focus:border-blue-500"
            >
              <option value="">全部状态</option>
              <option :value="ArticleStatus.Pending">待审核</option>
              <option :value="ArticleStatus.Approved">已通过</option>
              <option :value="ArticleStatus.Rejected">已拒绝</option>
            </select>
          </div>
          
          <div>
            <label for="category" class="block text-sm font-medium text-gray-700 mb-2">分类</label>
            <select
              id="category"
              v-model="filters.category"
              class="w-full px-3 py-2 border border-gray-300 rounded-md focus:ring-blue-500 focus:border-blue-500"
            >
              <option value="">全部分类</option>
              <option v-for="category in categories" :key="category.uuid" :value="category.uuid">
                {{ category.name }}
              </option>
            </select>
          </div>
          
          <div>
            <label for="search" class="block text-sm font-medium text-gray-700 mb-2">搜索</label>
            <input
              id="search"
              v-model="filters.search"
              type="text"
              placeholder="搜索标题..."
              class="w-full px-3 py-2 border border-gray-300 rounded-md focus:ring-blue-500 focus:border-blue-500"
            />
          </div>
          
          <div class="flex items-end">
            <button
              @click="applyFilters"
              class="w-full bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700 transition-colors"
            >
              搜索
            </button>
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
          <div class="flex items-center justify-between">
            <h3 class="text-lg font-medium text-gray-900">文章列表</h3>
            <p class="text-sm text-gray-600">共 {{ total }} 篇文章</p>
          </div>
        </div>
        
        <div v-if="articles.length === 0" class="text-center py-12">
          <div class="text-gray-400 mb-4">
            <svg class="w-16 h-16 mx-auto" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path>
            </svg>
          </div>
          <h3 class="text-lg font-medium text-gray-900 mb-2">暂无文章</h3>
          <p class="text-gray-600">没有找到符合条件的文章</p>
        </div>
        
        <div v-else class="overflow-x-auto">
          <table class="min-w-full divide-y divide-gray-200">
            <thead class="bg-gray-50">
              <tr>
                <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  名称
                </th>
                <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  分类
                </th>
                <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  状态
                </th>
                <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  提交时间
                </th>
                <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  发布时间
                </th>
                <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  阅读数
                </th>
                <th scope="col" class="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">
                  操作
                </th>
              </tr>
            </thead>
            <tbody class="bg-white divide-y divide-gray-200">
              <tr
                v-for="article in articles"
                :key="article.uuid"
                class="hover:bg-gray-50 transition-colors"
              >
                <td class="px-6 py-4">
                  <div class="text-sm">
                    <div class="font-medium text-gray-900 truncate max-w-xs" :title="article.title">
                      {{ article.title }}
                    </div>
                    <div class="text-gray-500 truncate max-w-xs" :title="extractSummary(article.content)">
                      {{ truncateContent(extractSummary(article.content), 20) }}
                    </div>
                  </div>
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <span class="px-2 py-1 inline-flex text-xs leading-5 font-semibold rounded-full bg-blue-100 text-blue-800">
                    {{ article.category }}
                  </span>
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <span class="px-2 py-1 inline-flex text-xs leading-5 font-semibold rounded-full" :class="ArticleStatusHelper.getColorClass(article.status)">
                    {{ ArticleStatusHelper.getDisplayName(article.status) }}
                  </span>
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  {{ formatDateShort(article.createTime) }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  {{ article.publishTime ? formatDateShort(article.publishTime) : '-' }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  {{ article.viewCount }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                  <button
                    @click="viewArticle(article)"
                    class="text-blue-600 hover:text-blue-900 mr-3"
                  >
                    查看
                  </button>
                  <button
                    @click="deleteArticle(article)"
                    class="text-red-600 hover:text-red-900"
                  >
                    删除
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- 分页 -->
      <div v-if="total > pageSize" class="mt-6 flex justify-center">
        <nav class="flex items-center space-x-2">
          <button
            @click="goToPage(currentPage - 1)"
            :disabled="currentPage <= 1"
            class="px-3 py-2 rounded-md bg-white border border-gray-300 text-gray-500 hover:bg-gray-50 disabled:opacity-50 disabled:cursor-not-allowed"
          >
            上一页
          </button>
          
          <span class="px-4 py-2 text-gray-700">
            第 {{ currentPage }} 页，共 {{ Math.ceil(total / pageSize) }} 页
          </span>
          
          <button
            @click="goToPage(currentPage + 1)"
            :disabled="currentPage >= Math.ceil(total / pageSize)"
            class="px-3 py-2 rounded-md bg-white border border-gray-300 text-gray-500 hover:bg-gray-50 disabled:opacity-50 disabled:cursor-not-allowed"
          >
            下一页
          </button>
        </nav>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import { useRouter } from 'vue-router'
import { formatDateShort } from '@/utils/dateFormatter'
import AdminNavBar from '@/features/admin/components/AdminNavBar.vue'
import { adminService } from '@/features/admin/services/admin.service'
import { useAuthStore } from '@/features/auth/stores/auth.store'
import { ArticleStatus } from '@/constants/enums/articleStatus'
import type { Category } from '@/features/post/types/category.type'
import { ArticleStatusHelper } from '@/constants/enums/articleStatus'
import type { AdminArticleListItem } from '@/features/admin/types/adminArticle.type'
import { categoryService } from '@/features/post/services/category.service'

const router = useRouter()
const isAuthenticated = ref(false)
const categories = ref<Category[]>([])

const articles = ref<AdminArticleListItem[]>([])
const loading = ref(false)
const total = ref(0)
const currentPage = ref(1)
const pageSize = ref(20)

const filters = ref<{ status: ArticleStatus | ''; category: string; search: string }>({
  status: '',
  category: '',
  search: ''
})

type AdminArticleQuery = {
  page: number
  pageSize: number
  status?: ArticleStatus
  category?: string
  search?: string
}

const loadArticles = async () => {
  loading.value = true
  try {
    const params: AdminArticleQuery = {
      page: currentPage.value,
      pageSize: pageSize.value
    }
    
    if (filters.value.status) {
      params.status = filters.value.status
    }
    
    if (filters.value.category) {
      params.category = filters.value.category
    }
    
    if (filters.value.search) {
      params.search = filters.value.search
    }
    
    const data = await adminService.fetchAllArticles(params)
    articles.value = data.data || []
    total.value = data.total || 0
  } catch (error) {
    console.error('Failed to load articles:', error)
  } finally {
    loading.value = false
  }
}

const applyFilters = () => {
  currentPage.value = 1
  loadArticles()
}

const goToPage = (page: number) => {
  if (page < 1 || page > Math.ceil(total.value / pageSize.value)) {
    return
  }
  
  currentPage.value = page
  loadArticles()
}

const viewArticle = (article: AdminArticleListItem) => {
  window.open(`/admin-preview/${article.uuid}`, '_blank')
}

const deleteArticle = async (article: AdminArticleListItem) => {
  if (confirm(`确定要删除文章 "${article.title}" 吗？此操作为逻辑删除，可以恢复。`)) {
    try {
      await adminService.deleteArticle(article.uuid)
      await loadArticles()
      alert('文章已删除')
    } catch (error) {
      console.error('Failed to delete article:', error)
      alert('删除失败，请重试')
    }
  }
}


const extractSummary = (content: string): string => {
  const plainText = content
    .replace(/<[^>]*>/g, '')
    .replace(/[#*`~\[\]()]/g, '')
    .replace(/\n+/g, ' ')
    .trim()
  
  return plainText.length > 150 ? plainText.substring(0, 150) + '...' : plainText
}

const truncateContent = (text: string, maxLength: number): string => {
  if (text.length <= maxLength) {
    return text
  }
  return text.substring(0, maxLength) + '...'
}

// 监听筛选器变化，自动触发搜索
watch(() => filters.value.status, () => {
  applyFilters()
})

watch(() => filters.value.category, () => {
  applyFilters()
})

onMounted(async () => {
  const authStore = useAuthStore()
  // 检查是否已登录
  if (!authStore.hasLoggedIn()) {
    router.push('/admin/login?redirect=/admin/articles')
    return
  }
  isAuthenticated.value = true
  
  // 加载分类列表
  try {
    categories.value = await categoryService.fetchCategories()
  } catch (error) {
    console.error('Failed to load categories:', error)
  }
  
  await loadArticles()
})
</script>

<style scoped>
.line-clamp-2 {
  display: -webkit-box;
  -webkit-line-clamp: 2;
  line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
</style>
