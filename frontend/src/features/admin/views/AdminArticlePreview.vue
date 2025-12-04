<template>
  <div class="min-h-screen bg-base-200">
    <AdminNavBar />
    <div class="container mx-auto px-4 py-8">
      <!-- 管理员提示 -->
      <div class="alert alert-info mb-6">
        <font-awesome-icon icon="triangle-exclamation" class="text-xl" />
        <span>管理员预览模式 - 可以查看任何状态的文章</span>
      </div>

      <!-- 文章内容 -->
      <div v-if="loading" class="flex justify-center items-center py-20">
        <span class="loading loading-spinner loading-lg"></span>
      </div>

      <div v-else-if="article" class="bg-white rounded-lg shadow-lg p-8">
        <!-- 文章状态标签 -->
        <div class="mb-4">
          <span 
            class="badge"
            :class="{
              'badge-warning': article.status === 'Pending',
              'badge-success': article.status === 'Approved',
              'badge-error': article.status === 'Rejected'
            }"
          >
            {{ getStatusText(article.status) }}
          </span>
        </div>

        <!-- 文章标题 -->
        <h1 class="text-4xl font-bold mb-4">{{ article.title }}</h1>

        <!-- 文章元信息 -->
        <div class="flex items-center gap-4 text-sm text-gray-500 mb-6">
          <span v-if="article.authorName">
            <font-awesome-icon icon="user" class="mr-1" />
            {{ article.authorName }}
          </span>
          <span v-if="article.category">
            <font-awesome-icon icon="tag" class="mr-1" />
            {{ article.category }}
          </span>
        </div>

        <!-- 文章内容 -->
        <div 
          class="prose max-w-none"
          v-html="renderedContent"
        ></div>

        <!-- 操作按钮 -->
        <div class="mt-8 flex gap-4">
          <button 
            v-if="article.status === 'Pending'"
            @click="approveArticle" 
            class="btn btn-success"
          >
            <font-awesome-icon icon="check-circle" />
            通过审核
          </button>
          <button 
            v-if="article.status === 'Pending'"
            @click="rejectArticle" 
            class="btn btn-error"
          >
            <font-awesome-icon icon="times-circle" />
            拒绝
          </button>
          <button @click="$router.back()" class="btn btn-ghost md:hidden">
            返回
          </button>
        </div>
      </div>

      <div v-else class="text-center py-20">
        <p class="text-gray-500">文章不存在</p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AdminNavBar from '@/features/admin/components/AdminNavBar.vue'
import { adminService } from '@/features/admin/services/admin.service'
import type { Article } from '@/features/post/types/article.type'
import { marked } from 'marked'
import DOMPurify from 'dompurify'

const route = useRoute()
const router = useRouter()
const article = ref<Article | null>(null)
const loading = ref(true)

const renderedContent = computed(() => {
  if (!article.value) return ''
  
  if (article.value.contentType === 'Markdown') {
    const html = marked(article.value.content)
    return DOMPurify.sanitize(html)
  }
  
  return DOMPurify.sanitize(article.value.content)
})

const getStatusText = (status: string) => {
  const statusMap: Record<string, string> = {
    'Pending': '待审核',
    'Approved': '已通过',
    'Rejected': '已拒绝'
  }
  return statusMap[status] || status
}

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('zh-CN', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  })
}

const fetchArticle = async () => {
  try {
    loading.value = true
    const id = route.params.id as string
    // 使用管理员接口获取文章（可以查看任何状态）
    article.value = await adminService.getArticleById(id)
  } catch (error) {
    console.error('获取文章失败:', error)
    article.value = null
  } finally {
    loading.value = false
  }
}

const approveArticle = async () => {
  if (!article.value) return
  
  try {
    await adminService.approveArticle(article.value.uuid)
    alert('文章已通过审核')
    router.push('/admin/review')
  } catch (error) {
    console.error('审核失败:', error)
    alert('审核失败，请重试')
  }
}

const rejectArticle = async () => {
  if (!article.value) return
  
  if (!confirm('确定要拒绝这篇文章吗？')) return
  
  try {
    await adminService.rejectArticle(article.value.uuid)
    alert('文章已拒绝')
    router.push('/admin/review')
  } catch (error) {
    console.error('拒绝失败:', error)
    alert('操作失败，请重试')
  }
}

onMounted(() => {
  fetchArticle()
})
</script>

<style scoped>
.prose {
  color: #1f2937;
  line-height: 1.75;
}

.prose h1,
.prose h2,
.prose h3 {
  font-weight: 700;
  margin-top: 1.5rem;
  margin-bottom: 1rem;
}

.prose h1 {
  font-size: 1.875rem;
}

.prose h2 {
  font-size: 1.5rem;
}

.prose h3 {
  font-size: 1.25rem;
}

.prose p {
  margin-bottom: 1rem;
}

.prose code {
  background-color: #f3f4f6;
  padding: 0.125rem 0.5rem;
  border-radius: 0.25rem;
  font-size: 0.875rem;
}

.prose pre {
  background-color: #111827;
  color: #f3f4f6;
  padding: 1rem;
  border-radius: 0.5rem;
  overflow-x: auto;
  margin-bottom: 1rem;
}

.prose pre code {
  background-color: transparent;
  padding: 0;
}
</style>
