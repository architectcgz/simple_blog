<template>
  <div class="min-h-screen bg-base-100">
    <NavBar />

    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <!-- 草稿提示 -->
      <div v-if="draft" class="mb-6 rounded-md border border-warning/30 bg-warning/10 px-4 py-3 text-sm text-warning">
        检测到未完成草稿：{{ draft.title || '未命名' }}
        <span class="ml-3 space-x-2">
          <router-link :to="resumeLink" class="font-medium underline">继续写作</router-link>
          <button type="button" class="underline" @click="clearDraft">清除</button>
        </span>
      </div>


      <!-- 加载状态 -->
      <div v-if="loading" class="py-16 text-center text-base-content/70">
        正在加载文章...
      </div>

      <!-- 错误状态 -->
      <div v-else-if="error" class="rounded-md border border-error/30 bg-error/5 px-4 py-6 text-center text-error">
        <p class="font-medium">加载失败：{{ error }}</p>
        <button class="btn btn-link mt-2" @click="loadArticles">重试</button>
      </div>

      <!-- 文章列表 -->
      <div v-else-if="articles.length > 0">
        <div class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-5 2xl:grid-cols-6 gap-3 md:gap-4">
          <ArticleCard
            v-for="article in articles"
            :key="article.uuid"
            :article="article"
          />
        </div>
      </div>

      <!-- 空状态 -->
      <div v-else class="py-20 text-center text-base-content/60">
        <p>暂无文章</p>
      </div>

      <!-- 分页 -->
      <div v-if="total > pageSize" class="mt-12 flex justify-center gap-4 text-sm text-base-content/70">
        <button
          class="btn btn-outline btn-sm"
          :disabled="page <= 1"
          @click="goToPage(page - 1)"
        >
          上一页
        </button>
        <span>第 {{ page }} 页 / 共 {{ Math.ceil(total / pageSize) }} 页</span>
        <button
          class="btn btn-outline btn-sm"
          :disabled="page >= Math.ceil(total / pageSize)"
          @click="goToPage(page + 1)"
        >
          下一页
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import NavBar from '@/components/NavBar.vue'
import ArticleCard from '../components/ArticleCard.vue'
import { articleService } from '@/features/post/services/article.service'
import type { Article } from '@/features/post/types/article.type'

const articles = ref<Article[]>([])
const total = ref(0)
const page = ref(1)
const pageSize = ref(10)
const loading = ref(false)
const error = ref<string | null>(null)
const draft = ref<{ title: string; contentType: 'markdown'|'html' } | null>(null)
const resumeLink = ref('/write')

type ArticleQuery = {
  category?: string
  page?: number
  pageSize?: number
  status?: string
}

const loadArticles = async () => {
  try {
    loading.value = true
    error.value = null
    const params: ArticleQuery = {
      page: page.value,
      pageSize: pageSize.value
    }
    const result = await articleService.fetchArticles(params)
    articles.value = result.data || []
    total.value = result.total || 0
  } catch (err) {
    error.value = '加载文章失败，请稍后重试'
    articles.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

const goToPage = async (next: number) => {
  const max = Math.ceil(total.value / pageSize.value)
  if (next < 1 || next > max) return
  page.value = next
  await loadArticles()
}

onMounted(async () => {
  await loadArticles()
  try {
    const raw = localStorage.getItem('draft:write')
    if (raw) {
      const data = JSON.parse(raw)
      if ((data?.title || data?.content) && (data?.contentType === 'markdown' || data?.contentType === 'html')) {
        draft.value = { title: data.title || '未命名', contentType: data.contentType }
        resumeLink.value = `/write?type=${data.contentType === 'html' ? 'rich' : 'markdown'}`
      }
    }
  } catch {}
})

const clearDraft = () => {
  localStorage.removeItem('draft:write')
  draft.value = null
}
</script>
