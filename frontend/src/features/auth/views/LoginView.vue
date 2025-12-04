<template>
  <div class="min-h-screen bg-gradient-to-br from-base-200 to-base-300 flex items-center justify-center p-4">
    <div class="w-full max-w-md">
      <div class="bg-base-100 rounded-2xl shadow-xl overflow-hidden border border-base-300">
        <div class="p-8">
          <div class="text-center mb-8">
            <h1 class="text-3xl font-bold text-primary mb-2">随写</h1>
            <h2 class="text-xl font-semibold text-base-content">欢迎回来</h2>
            <p class="text-base-content/70 mt-2">请登录您的账号</p>
          </div>

          <form @submit.prevent="handleLogin" class="space-y-4">
            <div>
              <label for="email" class="block text-sm font-medium text-base-content mb-1">
                邮箱
              </label>
              <input
                v-model="formData.email"
                type="email"
                id="email"
                placeholder="请输入邮箱"
                required
                class="w-full px-4 py-2.5 rounded-lg border border-base-300 bg-base-100 focus:ring-2 focus:ring-primary focus:border-primary transition"
                :class="{ 'border-error': error }"
              />
            </div>

            <div>
              <label for="password" class="block text-sm font-medium text-base-content mb-1">
                密码
              </label>
              <input
                v-model="formData.password"
                type="password"
                id="password"
                placeholder="请输入密码"
                required
                class="w-full px-4 py-2.5 rounded-lg border border-base-300 bg-base-100 focus:ring-2 focus:ring-primary focus:border-primary transition"
                :class="{ 'border-error': error }"
              />
            </div>

            <div v-if="error" class="alert alert-error">
              <font-awesome-icon icon="circle-exclamation" />
              <span>{{ error }}</span>
            </div>

            <button
              type="submit"
              :disabled="loading"
              class="w-full bg-primary text-primary-content py-3 px-4 rounded-lg font-medium hover:bg-primary/90 transition disabled:opacity-50 disabled:cursor-not-allowed flex items-center justify-center gap-2"
            >
              <span v-if="loading" class="loading loading-spinner loading-sm"></span>
              <span>{{ loading ? '登录中...' : '登录' }}</span>
            </button>
          </form>
        </div>
        
        <div class="bg-base-200 px-8 py-6 text-center border-t border-base-300">
          <p class="text-base-content/70">
            还没有账号？
            <router-link to="/register" class="font-medium text-primary hover:text-primary/80">
              立即注册
            </router-link>
          </p>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthService } from '../services/auth.service'
import { useAuthStore } from '../stores/auth.store'

const router = useRouter()
const route = useRoute()
const authStore = useAuthStore()
const { userLogin: login } = useAuthService()

const formData = ref({
  email: '',
  password: ''
})

const loading = ref(false)
const error = ref('')

const handleLogin = async () => {
  error.value = ''
  loading.value = true

  try {
    const response = await login(formData.value)

    // 使用 authStore 保存认证信息
    authStore.saveUserAuth(response.token, response.user)

    // 跳转到目标页面或首页
    const redirect = route.query.redirect as string || '/'
    router.push(redirect)
  } catch (err: any) {
    error.value = err.response?.data?.message || '登录失败，请检查邮箱和密码'
  } finally {
    loading.value = false
  }
}
</script>
