<template>
  <nav class="bg-white border-b border-base-300 sticky top-0 z-40">
    <div class="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 h-14 flex items-center justify-between">
      <router-link to="/" class="text-xl font-bold bg-gradient-to-r from-blue-600 to-purple-600 bg-clip-text text-transparent">
        随写
      </router-link>
      <div class="flex items-center gap-4 text-sm">
        <div class="relative" v-if="categories.length > 0" @mouseenter="handleCategoryMenuEnter" @mouseleave="handleCategoryMenuLeave">
          <div class="text-base-content/80 hover:text-primary transition-colors cursor-pointer px-3 py-2">
            分类
          </div>
          <ul 
            v-show="showCategories"
            class="absolute left-0 top-full pt-1 w-48 z-50"
            @mouseenter="handleCategoryMenuEnter"
            @mouseleave="handleCategoryMenuLeave"
          >
            <div class="bg-base-100 rounded-box shadow-lg border border-base-300 py-2">
              <li v-for="category in categories" :key="category.uuid">
                <router-link 
                  :to="`/categories/${category.uuid}`"
                  class="block px-4 py-2 hover:bg-base-200 transition-colors"
                  @click="showCategories = false"
                >
                  {{ category.name }}
                </router-link>
              </li>
            </div>
          </ul>
        </div>
        
        <template v-if="isAdmin">
          <router-link to="/admin" class="btn btn-ghost btn-sm">
            管理员
          </router-link>
        </template>
        
        <template v-else-if="authStore.isLoggedIn">
          <button @click="showModal = true" class="btn btn-primary btn-sm">
            写文章
          </button>
          <div class="relative" @mouseenter="handleUserMenuEnter" @mouseleave="handleUserMenuLeave">
            <div class="text-base-content/80 hover:text-primary transition-colors cursor-pointer px-3 py-2">
              {{ authStore.username }}
            </div>
            <ul 
              v-show="showUserMenu"
              class="absolute right-0 top-full mt-1 w-32 bg-base-100 rounded-box shadow-lg border border-base-300 py-2 z-50"
              @mouseenter="handleUserMenuEnter"
              @mouseleave="handleUserMenuLeave"
            >
              <li>
                <button @click="handleLogout" class="block w-full text-left px-4 py-2 hover:bg-base-200 transition-colors">
                  退出登录
                </button>
              </li>
            </ul>
          </div>
        </template>
        
        <template v-else>
          <router-link to="/login" class="btn btn-ghost btn-sm">
            登录
          </router-link>
          <button @click="showModal = true" class="btn btn-primary btn-sm">
            写文章
          </button>
        </template>
      </div>
    </div>
  </nav>

  <!-- 编辑器选择模态框 -->
  <div :class="['modal', { 'modal-open': showModal }]">
    <div class="modal-box">
      <h3 class="font-bold text-lg mb-4">选择编辑器</h3>
      <div class="space-y-3">
        <button @click="selectEditor(EditorType.Markdown)" class="btn btn-outline btn-block justify-start gap-3">
          <span class="text-lg">📝</span>
          <div class="text-left">
            <div class="font-semibold">Markdown 编辑器</div>
            <div class="text-xs opacity-70">适合技术文档，支持代码高亮</div>
          </div>
        </button>
        <button @click="selectEditor(EditorType.Rich)" class="btn btn-outline btn-block justify-start gap-3">
          <span class="text-lg">✏️</span>
          <div class="text-left">
            <div class="font-semibold">富文本编辑器</div>
            <div class="text-xs opacity-70">所见即所得，适合图文排版</div>
          </div>
        </button>
      </div>
      <div class="modal-action">
        <button @click="showModal = false" class="btn btn-ghost">取消</button>
      </div>
    </div>
    <div class="modal-backdrop" @click="showModal = false"></div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { categoryService } from '@/features/post/services/category.service'
import type { Category } from '@/features/post/types/category.type'
import { useAuthStore } from '@/features/auth/stores/auth.store'
import { isAdmin as checkIsAdmin } from '@/utils/jwtUtil'
import { EditorType } from '@/constants/enums/editorType'

const router = useRouter()
const authStore = useAuthStore()
const categories = ref<Category[]>([])
const showModal = ref(false)
const showCategories = ref(false)
const showUserMenu = ref(false)
let userMenuTimer: ReturnType<typeof setTimeout> | null = null
let categoryMenuTimer: ReturnType<typeof setTimeout> | null = null

// 初始化认证状态
authStore.initAuth()

// 检测是否为管理员（通过解析 JWT Token）
const isAdmin = computed(() => {
  // 管理员登录后 token 存储在 'token' key 中
  const token = localStorage.getItem('token')
  return checkIsAdmin(token)
})

const selectEditor = (type: EditorType) => {
  showModal.value = false
  router.push(`/write?type=${type}`)
}

const handleCategoryMenuEnter = () => {
  if (categoryMenuTimer) {
    clearTimeout(categoryMenuTimer)
    categoryMenuTimer = null
  }
  showCategories.value = true
}

const handleCategoryMenuLeave = () => {
  categoryMenuTimer = setTimeout(() => {
    showCategories.value = false
  }, 200) // 200ms 延迟关闭
}

const handleUserMenuEnter = () => {
  if (userMenuTimer) {
    clearTimeout(userMenuTimer)
    userMenuTimer = null
  }
  showUserMenu.value = true
}

const handleUserMenuLeave = () => {
  userMenuTimer = setTimeout(() => {
    showUserMenu.value = false
  }, 200) // 200ms 延迟关闭
}

const handleLogout = () => {
  authStore.clearAuthState()
  showUserMenu.value = false
  if (userMenuTimer) {
    clearTimeout(userMenuTimer)
    userMenuTimer = null
  }
  router.push('/')
}

onMounted(async () => {
  categories.value = await categoryService.fetchCategories()
})
</script>
