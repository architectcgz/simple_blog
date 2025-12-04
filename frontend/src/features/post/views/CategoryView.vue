<template>
  <div class="min-h-screen bg-base-100">
    <NavBar />
    
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <!-- 页面标题 -->
      <div class="mb-8">
        <!-- 返回按钮 - 仅移动端显示 -->
        <div class="flex items-center space-x-4 mb-4 md:hidden">
          <button
            @click="$router.push('/')"
            class="flex items-center text-gray-600 hover:text-gray-800 transition-colors"
          >
            <font-awesome-icon icon="arrow-left" class="w-4 h-4 mr-2" />
            返回首页
          </button>
        </div>
        
        <h1 class="text-3xl font-bold text-gray-900">
          分类: {{ categoryName }}
        </h1>
        <p class="text-gray-600 mt-2">
          浏览 "{{ categoryName }}" 分类下的所有文章
        </p>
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
        <div class="mb-6">
          <p class="text-gray-600">
            共找到 {{ total }} 篇文章
          </p>
        </div>
        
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
        <p class="mb-2">该分类下暂无文章</p>
        <router-link to="/write" class="btn btn-primary btn-sm mt-4">
          写第一篇文章
        </router-link>
      </div>

      <!-- 分页 -->
      <div v-if="total > pageSize" class="mt-12 flex justify-center gap-4 text-sm text-gray-600">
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
import { onMounted, computed, ref } from 'vue'
import { useRoute } from 'vue-router'
import NavBar from '@/components/NavBar.vue'
import ArticleCard from '@/features/home/components/ArticleCard.vue'
import { articleService } from '@/features/post/services/article.service'
import type { Article } from '@/features/post/types/article.type'

const route = useRoute()
const articles = ref<Article[]>([])
const total = ref(0)
const page = ref(1)
const pageSize = ref(10)
const loading = ref(false)
const error = ref<string | null>(null)
const categoryName = ref('')

const categoryUuid = computed(() => route.params.uuid as string)

const loadArticles = async () => {
  try {
    loading.value = true
    error.value = null
    const params = {
      categoryUuid: categoryUuid.value,
      page: page.value,
      pageSize: pageSize.value
    }
    const result = await articleService.fetchArticles(params)
    articles.value = result.data
    total.value = result.total
    
    // 从第一篇文章获取分类名称
    if (result.data.length > 0 && result.data[0]?.category) {
      categoryName.value = result.data[0].category
    }
  } catch (err: any) {
    error.value = err.response?.data?.message || '加载失败，请重试'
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
})
</script>
