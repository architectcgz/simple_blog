<template>
  <div class="min-h-screen bg-gray-50">
    <AdminNavBar />
    
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <!-- 页面标题 -->
      <div class="mb-8">
        <h1 class="text-3xl font-bold text-gray-900 mb-2">分类管理</h1>
        <p class="text-gray-600">管理系统中的所有分类</p>
      </div>

      <!-- 添加新分类 -->
      <div class="bg-white rounded-lg shadow mb-6 p-6">
        <h3 class="text-lg font-medium text-gray-900 mb-4">添加新分类</h3>
        <div class="flex space-x-4">
          <input
            v-model="newCategoryName"
            type="text"
            placeholder="输入新分类名称"
            class="flex-1 px-4 py-2 border border-gray-300 rounded-md focus:ring-blue-500 focus:border-blue-500"
          />
          <button
            @click="addCategory"
            :disabled="!newCategoryName.trim() || loading"
            class="bg-blue-600 text-white px-6 py-2 rounded-md hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
          >
            添加分类
          </button>
        </div>
      </div>

      <!-- 加载状态 -->
      <div v-if="loading" class="text-center py-12">
        <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600 mx-auto mb-4"></div>
        <p class="text-gray-600">加载中...</p>
      </div>

      <!-- 分类列表 -->
      <div v-else class="bg-white rounded-lg shadow overflow-hidden">
        <div class="px-6 py-4 border-b border-gray-200">
          <div class="flex items-center justify-between">
            <h3 class="text-lg font-medium text-gray-900">分类列表</h3>
            <p class="text-sm text-gray-600">共 {{ categories.length }} 个分类</p>
          </div>
        </div>
        
        <div v-if="categories.length === 0" class="text-center py-12">
          <div class="text-gray-400 mb-4">
            <svg class="w-16 h-16 mx-auto" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M7 7h.01M7 3h5c.512 0 1.024.195 1.414.586l7 7a2 2 0 010 2.828l-7 7a2 2 0 01-2.828 0l-7-7A1.994 1.994 0 013 12V7a4 4 0 014-4z"></path>
            </svg>
          </div>
          <h3 class="text-lg font-medium text-gray-900 mb-2">暂无分类</h3>
          <p class="text-gray-600">还没有创建任何分类</p>
        </div>
        
        <div v-else class="divide-y divide-gray-200">
          <div
            v-for="category in categories"
            :key="category.uuid"
            class="p-6 hover:bg-gray-50 transition-colors"
          >
            <div class="flex items-center justify-between">
              <div class="flex-1">
                <h4 class="text-lg font-medium text-gray-900">
                  {{ category.name }}
                </h4>
                <div class="flex items-center space-x-4 text-sm text-gray-500 mt-1">
                  <span>文章数量: {{ category.articleCount || 0 }}</span>
                  <span>创建时间: {{ formatDate(category.createdAt) }}</span>
                </div>
              </div>
              
              <div class="flex items-center space-x-2">
                <button
                  @click="editCategory(category)"
                  class="px-3 py-1 text-sm text-blue-600 hover:text-blue-800 transition-colors"
                >
                  编辑
                </button>
                <button
                  @click="deleteCategory(category)"
                  :disabled="(category.articleCount || 0) > 0"
                  class="px-3 py-1 text-sm text-red-600 hover:text-red-800 disabled:text-gray-400 disabled:cursor-not-allowed transition-colors"
                >
                  删除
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
import AdminNavBar from '@/features/admin/components/AdminNavBar.vue'
import { adminService } from '@/features/admin/services/admin.service'
import { categoryService } from '@/features/post/services/category.service'
import type { AdminCategory } from '@/features/admin/types/adminCategory.type'
import { useAuthStore } from '@/features/auth/stores/auth.store'

const router = useRouter()
const isAuthenticated = ref(false)
const loading = ref(false)

const categories = ref<AdminCategory[]>([])
const newCategoryName = ref('')

const loadCategories = async () => {
  loading.value = true
  categories.value = await categoryService.fetchCategories()
  loading.value = false
}

const addCategory = async () => {
  if (!newCategoryName.value.trim()) return
  
  try {
    await categoryService.createCategory(newCategoryName.value.trim())
    newCategoryName.value = ''
    await loadCategories()
    alert('分类添加成功')
  } catch (error) {
    console.error('Failed to add category:', error)
    alert('添加分类失败，请重试')
  }
}

const editCategory = async (category: AdminCategory) => {
  const newName = prompt('请输入新的分类名称:', category.name)
  if (newName && newName.trim() && newName !== category.name) {
    try {
      await categoryService.updateCategory(category.uuid, newName.trim())
      await loadCategories()
      alert('分类更新成功')
    } catch (error) {
      console.error('Failed to update category:', error)
      alert('更新分类失败，请重试')
    }
  }
}

const deleteCategory = async (category: AdminCategory) => {
  if ((category.articleCount || 0) > 0) {
    alert('该分类下有文章，无法删除')
    return
  }
  
  if (confirm(`确定要删除分类 "${category.name}" 吗？此操作为逻辑删除，可以恢复。`)) {
    try {
      await categoryService.deleteCategory(category.uuid)
      await loadCategories()
      alert('分类删除成功')
    } catch (error) {
      console.error('Failed to delete category:', error)
      alert('删除分类失败，请重试')
    }
  }
}

const formatDate = (dateString?: string): string => {
  if (!dateString) return ''
  const date = new Date(dateString)
  return date.toLocaleDateString('zh-CN', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  })
}

onMounted(async () => {
  const authStore = useAuthStore()
  // 检查是否已登录
  if (!authStore.hasLoggedIn()) {
    router.push('/admin/login?redirect=/admin/categories')
    return
  }
  isAuthenticated.value = true
  await loadCategories()
})
</script>
