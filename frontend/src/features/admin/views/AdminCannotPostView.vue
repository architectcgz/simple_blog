<template>
  <div class="min-h-screen bg-gray-50 flex items-center justify-center px-4">
    <div class="max-w-md w-full text-center">
      <!-- 图标 -->
      <div class="mb-8">
        <div class="mx-auto flex items-center justify-center h-24 w-24 rounded-full bg-yellow-100">
          <svg class="h-12 w-12 text-yellow-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z"></path>
          </svg>
        </div>
      </div>

      <!-- 标题和描述 -->
      <h1 class="text-3xl font-bold text-gray-900 mb-4">无法发表文章</h1>
      <p class="text-lg text-gray-600 mb-4">
        请使用用户账号发表文章
      </p>
      <p class="text-sm text-gray-500 mb-8">
        管理员账号仅用于审核和管理，不能直接发表文章。<br>
        如需发表文章，请退出管理员账号并使用普通用户账号登录。
      </p>

      <!-- 操作按钮 -->
      <div class="space-y-3">
        <button
          @click="logout"
          class="w-full px-6 py-3 bg-blue-600 text-white font-medium rounded-lg hover:bg-blue-700 transition-colors"
        >
          退出登录
        </button>
        <button
          @click="goToAdmin"
          class="w-full px-6 py-3 bg-gray-200 text-gray-700 font-medium rounded-lg hover:bg-gray-300 transition-colors"
        >
          前往管理后台
        </button>
        <button
          @click="goHome"
          class="w-full px-6 py-3 border border-gray-300 text-gray-700 font-medium rounded-lg hover:bg-gray-50 transition-colors"
        >
          返回首页
        </button>
      </div>

      <!-- 额外信息 -->
      <div class="mt-8 p-4 bg-blue-50 rounded-lg text-left">
        <p class="text-sm text-blue-800 font-medium mb-2">💡 提示</p>
        <p class="text-sm text-blue-700">
          如果您需要发表文章，请注册或登录普通用户账号。普通用户可以发表文章，文章将在管理员审核通过后发布。
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/features/auth/stores/auth.store'

const router = useRouter()
const authStore = useAuthStore()

const goHome = () => {
  router.push('/')
}

const goToAdmin = () => {
  router.push('/admin')
}

const logout = async () => {
  await authStore.logout()
  router.push('/login')
}
</script>
