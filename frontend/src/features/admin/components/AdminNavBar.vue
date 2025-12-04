<template>
  <nav class="bg-white shadow-sm border-b border-gray-200">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <div class="flex justify-between h-16">
        <!-- 左侧：Logo + 导航 -->
        <div class="flex items-center flex-1 min-w-0">
          <!-- Logo -->
          <div class="flex-shrink-0 flex items-center mr-4">
            <router-link to="/" class="flex items-center space-x-2">
              <span class="text-2xl font-bold bg-gradient-to-r from-blue-600 to-purple-600 bg-clip-text text-transparent">
                随写
              </span>
              <span class="px-2 py-0.5 text-xs font-medium bg-blue-50 text-blue-700 rounded-full border border-blue-200">
                管理后台
              </span>
            </router-link>
          </div>
          
          <!-- 桌面端导航菜单（大屏） -->
          <div class="hidden lg:flex lg:space-x-1">
            <router-link
              to="/admin/review"
              class="inline-flex items-center px-4 py-2 rounded-lg text-sm font-medium transition-all duration-200"
              :class="isActive('/admin/review') 
                ? 'bg-blue-50 text-blue-700 shadow-sm' 
                : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900'"
            >
              <font-awesome-icon icon="clock" class="mr-2 h-4 w-4" />
              文章审核
            </router-link>
            
            <router-link
              to="/admin/articles"
              class="inline-flex items-center px-4 py-2 rounded-lg text-sm font-medium transition-all duration-200"
              :class="isActive('/admin/articles') 
                ? 'bg-blue-50 text-blue-700 shadow-sm' 
                : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900'"
            >
              <font-awesome-icon icon="file-lines" class="mr-2 h-4 w-4" />
              文章管理
            </router-link>
            
            <router-link
              to="/admin/categories"
              class="inline-flex items-center px-4 py-2 rounded-lg text-sm font-medium transition-all duration-200"
              :class="isActive('/admin/categories') 
                ? 'bg-blue-50 text-blue-700 shadow-sm' 
                : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900'"
            >
              <font-awesome-icon icon="tags" class="mr-2 h-4 w-4" />
              分类管理
            </router-link>
          </div>

          <!-- 中等屏幕下拉菜单 -->
          <div class="hidden md:block lg:hidden relative">
            <button
              @click="dropdownOpen = !dropdownOpen"
              class="inline-flex items-center px-4 py-2 rounded-lg text-sm font-medium text-gray-600 hover:bg-gray-50 hover:text-gray-900 transition-all duration-200"
            >
              <font-awesome-icon icon="bars" class="mr-2 h-4 w-4" />
              菜单
              <font-awesome-icon icon="chevron-down" class="ml-2 h-3 w-3" />
            </button>
            
            <!-- 下拉菜单内容 -->
            <div
              v-if="dropdownOpen"
              class="absolute left-0 mt-2 w-48 bg-white rounded-lg shadow-lg border border-gray-200 py-1 z-50"
            >
              <router-link
                to="/admin/review"
                @click="dropdownOpen = false"
                class="flex items-center px-4 py-2 text-sm font-medium hover:bg-gray-50 transition-colors"
                :class="isActive('/admin/review') ? 'text-blue-700 bg-blue-50' : 'text-gray-700'"
              >
                <font-awesome-icon icon="clock" class="mr-3 h-4 w-4" />
                文章审核
              </router-link>
              
              <router-link
                to="/admin/articles"
                @click="dropdownOpen = false"
                class="flex items-center px-4 py-2 text-sm font-medium hover:bg-gray-50 transition-colors"
                :class="isActive('/admin/articles') ? 'text-blue-700 bg-blue-50' : 'text-gray-700'"
              >
                <font-awesome-icon icon="file-lines" class="mr-3 h-4 w-4" />
                文章管理
              </router-link>
              
              <router-link
                to="/admin/categories"
                @click="dropdownOpen = false"
                class="flex items-center px-4 py-2 text-sm font-medium hover:bg-gray-50 transition-colors"
                :class="isActive('/admin/categories') ? 'text-blue-700 bg-blue-50' : 'text-gray-700'"
              >
                <font-awesome-icon icon="tags" class="mr-3 h-4 w-4" />
                分类管理
              </router-link>
            </div>
          </div>
        </div>
        
        <!-- 右侧菜单（桌面端） -->
        <div class="hidden md:flex items-center space-x-2 flex-shrink-0 ml-4">
          <router-link
            to="/"
            class="inline-flex items-center px-4 py-2 text-sm font-medium text-gray-600 hover:text-gray-900 hover:bg-gray-50 rounded-lg transition-all duration-200"
          >
            <font-awesome-icon icon="arrow-left" class="mr-2 h-4 w-4" />
            <span class="hidden xl:inline">返回首页</span>
            <span class="xl:hidden">首页</span>
          </router-link>
          
          <button
            @click="handleLogout"
            class="inline-flex items-center px-4 py-2 text-sm font-medium text-red-600 hover:text-red-700 hover:bg-red-50 rounded-lg transition-all duration-200"
          >
            <font-awesome-icon icon="right-from-bracket" class="mr-2 h-4 w-4" />
            <span class="hidden xl:inline">退出登录</span>
            <span class="xl:hidden">退出</span>
          </button>
        </div>

        <!-- 移动端菜单按钮 -->
        <div class="flex items-center md:hidden">
          <button
            @click="mobileMenuOpen = !mobileMenuOpen"
            class="inline-flex items-center justify-center p-2 rounded-lg text-gray-600 hover:text-gray-900 hover:bg-gray-50"
          >
            <font-awesome-icon :icon="mobileMenuOpen ? 'times' : 'bars'" class="h-6 w-6" />
          </button>
        </div>
      </div>
    </div>

    <!-- 移动端菜单 -->
    <div v-if="mobileMenuOpen" class="md:hidden border-t border-gray-200">
      <div class="px-2 pt-2 pb-3 space-y-1">
        <router-link
          to="/admin/review"
          @click="mobileMenuOpen = false"
          class="flex items-center px-3 py-2 rounded-lg text-base font-medium"
          :class="isActive('/admin/review') 
            ? 'bg-blue-50 text-blue-700' 
            : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900'"
        >
          <font-awesome-icon icon="clock" class="mr-3 h-5 w-5" />
          文章审核
        </router-link>
        
        <router-link
          to="/admin/articles"
          @click="mobileMenuOpen = false"
          class="flex items-center px-3 py-2 rounded-lg text-base font-medium"
          :class="isActive('/admin/articles') 
            ? 'bg-blue-50 text-blue-700' 
            : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900'"
        >
          <font-awesome-icon icon="file-lines" class="mr-3 h-5 w-5" />
          文章管理
        </router-link>
        
        <router-link
          to="/admin/categories"
          @click="mobileMenuOpen = false"
          class="flex items-center px-3 py-2 rounded-lg text-base font-medium"
          :class="isActive('/admin/categories') 
            ? 'bg-blue-50 text-blue-700' 
            : 'text-gray-600 hover:bg-gray-50 hover:text-gray-900'"
        >
          <font-awesome-icon icon="tags" class="mr-3 h-5 w-5" />
          分类管理
        </router-link>

        <div class="border-t border-gray-200 my-2"></div>

        <router-link
          to="/"
          @click="mobileMenuOpen = false"
          class="flex items-center px-3 py-2 rounded-lg text-base font-medium text-gray-600 hover:bg-gray-50 hover:text-gray-900"
        >
          <font-awesome-icon icon="arrow-left" class="mr-3 h-5 w-5" />
          返回首页
        </router-link>
        
        <button
          @click="handleLogout"
          class="w-full flex items-center px-3 py-2 rounded-lg text-base font-medium text-red-600 hover:bg-red-50 hover:text-red-700"
        >
          <font-awesome-icon icon="right-from-bracket" class="mr-3 h-5 w-5" />
          退出登录
        </button>
      </div>
    </div>
  </nav>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/features/auth/stores/auth.store'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()
const mobileMenuOpen = ref(false)
const dropdownOpen = ref(false)

const isActive = (path: string): boolean => {
  return route.path === path
}

const handleLogout = async () => {
  if (confirm('确定要退出登录吗？')) {
    try {
      await authStore.logout()
      router.push('/admin/login')
    } catch (error) {
      console.error('退出登录失败:', error)
      authStore.clearAuthState()
      router.push('/admin/login')
    }
  }
}
</script>
