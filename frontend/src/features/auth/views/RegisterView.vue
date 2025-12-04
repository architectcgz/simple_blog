<template>
  <div class="min-h-screen bg-gradient-to-br from-base-200 to-base-300 flex items-center justify-center p-4">
    <!-- 注册成功提示 -->
    <transition name="fade">
      <div v-if="showSuccess" class="fixed inset-0 z-50 flex items-center justify-center bg-black/50 backdrop-blur-sm">
        <div class="bg-base-100 rounded-2xl shadow-2xl p-8 text-center animate-scale-in max-w-md">
          <div class="text-6xl mb-4">✅</div>
          <h3 class="text-2xl font-bold text-success mb-2">注册成功！</h3>
          <p class="text-base-content/70 mb-4">欢迎加入随写</p>
          <p class="text-sm text-base-content/60">{{ countdown }} 秒后自动跳转到首页...</p>
          <div class="loading loading-spinner loading-lg text-primary mt-4"></div>
        </div>
      </div>
    </transition>

    <div class="w-full max-w-md">
      <div class="bg-base-100 rounded-2xl shadow-xl overflow-hidden border border-base-300">
        <div class="p-8">
          <div class="text-center mb-8">
            <h1 class="text-3xl font-bold text-primary mb-2">随写</h1>
            <h2 class="text-xl font-semibold text-base-content">创建账号</h2>
            <p class="text-base-content/70 mt-2">加入我们，开始写作之旅</p>
          </div>

          <form @submit.prevent="handleRegister" class="space-y-4">
            <div>
              <label for="email" class="block text-sm font-medium text-base-content mb-1">
                邮箱 <span class="text-error">*</span>
              </label>
              <input
                v-model="formData.email"
                type="email"
                id="email"
                placeholder="your@email.com"
                required
                class="w-full px-4 py-2.5 rounded-lg border border-base-300 bg-base-100 focus:ring-2 focus:ring-primary focus:border-primary transition"
                :class="{ 'border-error': errors.email }"
              />
              <p v-if="errors.email" class="text-error text-xs mt-1">{{ errors.email }}</p>
            </div>

            <div>
              <label for="password" class="block text-sm font-medium text-base-content mb-1">
                密码 <span class="text-error">*</span>
              </label>
              <input
                v-model="formData.password"
                type="password"
                id="password"
                placeholder="至少6个字符"
                required
                minlength="6"
                class="w-full px-4 py-2.5 rounded-lg border border-base-300 bg-base-100 focus:ring-2 focus:ring-primary focus:border-primary transition"
                :class="{ 'border-error': errors.password }"
              />
              <p v-if="errors.password" class="text-error text-xs mt-1">{{ errors.password }}</p>
            </div>

            <div>
              <label for="nickName" class="block text-sm font-medium text-base-content mb-1">
                昵称（选填）
              </label>
              <input
                v-model="formData.nickName"
                type="text"
                id="nickName"
                placeholder="显示名称"
                maxlength="15"
                class="w-full px-4 py-2.5 rounded-lg border border-base-300 bg-base-100 focus:ring-2 focus:ring-primary focus:border-primary transition"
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
              <span>{{ loading ? '注册中...' : '注册' }}</span>
            </button>
          </form>
        </div>
        
        <div class="bg-base-200 px-8 py-6 text-center border-t border-base-300">
          <p class="text-base-content/70">
            已有账号？
            <router-link to="/login" class="font-medium text-primary hover:text-primary/80">
              立即登录
            </router-link>
          </p>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthService } from '../services/auth.service'
import { useAuthStore } from '../stores/auth.store'

const router = useRouter()
const authStore = useAuthStore()
const { userRegister: register } = useAuthService()

const formData = ref({
  email: '',
  password: '',
  nickName: ''
})

const loading = ref(false)
const error = ref('')
const errors = ref({
  email: '',
  password: ''
})
const showSuccess = ref(false)
const countdown = ref(3)

const validateForm = () => {
  errors.value = { email: '', password: '' }
  let isValid = true

  if (formData.value.password.length < 6) {
    errors.value.password = '密码至少需要6个字符'
    isValid = false
  }

  return isValid
}

const startCountdown = () => {
  showSuccess.value = true
  countdown.value = 3
  
  const timer = setInterval(() => {
    countdown.value--
    if (countdown.value <= 0) {
      clearInterval(timer)
      router.push('/')
    }
  }, 1000)
}

const handleRegister = async () => {
  if (!validateForm()) {
    return
  }

  error.value = ''
  loading.value = true

  try {
    const response = await register(formData.value)

    // 使用 authStore 保存认证信息
    authStore.saveUserAuth(response.token, response.user)

    // 显示成功提示并开始倒计时
    loading.value = false
    startCountdown()
  } catch (err: any) {
    error.value = err.response?.data?.message || '注册失败，请稍后重试'
    loading.value = false
  }
}
</script>

<style scoped>
.fade-enter-active, .fade-leave-active {
  transition: opacity 0.3s ease;
}

.fade-enter-from, .fade-leave-to {
  opacity: 0;
}

.animate-scale-in {
  animation: scaleIn 0.3s ease-out;
}

@keyframes scaleIn {
  from {
    transform: scale(0.9);
    opacity: 0;
  }
  to {
    transform: scale(1);
    opacity: 1;
  }
}
</style>
