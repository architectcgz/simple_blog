<template>
  <div class="min-h-screen bg-gray-50 flex items-center justify-center px-4">
    <div class="max-w-md w-full text-center">
      <!-- 图标 -->
      <div class="mb-8">
        <div class="mx-auto flex items-center justify-center h-24 w-24 rounded-full bg-red-100">
          <svg class="h-12 w-12 text-red-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z"></path>
          </svg>
        </div>
      </div>

      <!-- 标题和描述 -->
      <h1 class="text-3xl font-bold text-gray-900 mb-4">访问受限</h1>
      <p class="text-lg text-gray-600 mb-8">
        抱歉，您没有权限访问管理后台。<br>
        该区域仅限管理员访问。
      </p>

      <!-- 操作按钮 -->
      <div class="space-y-3">
        <button
          @click="goHome"
          class="w-full px-6 py-3 bg-blue-600 text-white font-medium rounded-lg hover:bg-blue-700 transition-colors"
        >
          返回首页
        </button>
        <button
          @click="goBack"
          class="w-full px-6 py-3 bg-gray-200 text-gray-700 font-medium rounded-lg hover:bg-gray-300 transition-colors"
        >
          返回上一页
        </button>
      </div>

      <!-- 额外信息 -->
      <div class="mt-8 text-sm text-gray-500">
        <p>如果您是管理员，请</p>
        <router-link
          to="/admin/login"
          class="text-blue-600 hover:text-blue-800 font-medium"
        >
          点击此处登录管理后台
        </router-link>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'

const router = useRouter()

const goHome = () => {
  router.push('/')
}

const goBack = () => {
  router.back()
}
</script>
