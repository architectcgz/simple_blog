<template>
  <div class="min-h-screen bg-gray-50">
    <!-- 导航栏 -->
    <NavBar />

    <!-- 错误信息 -->
    <div v-if="error" class="flex items-center justify-center min-h-screen pt-16">
      <div class="text-center p-10 max-w-2xl">
        <font-awesome-icon icon="triangle-exclamation" class="text-6xl text-red-500 mb-6" />
        <h2 class="text-2xl font-semibold mb-4">加载失败</h2>
        <p class="text-gray-600 mb-6">{{ error }}</p>
        <button
          class="px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700"
          @click="router.push('/')"
        >
          返回首页
        </button>
      </div>
    </div>

    <!-- 加载中 -->
    <div v-else-if="loading" class="flex justify-center items-center min-h-screen pt-16">
      <div class="text-center">
        <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600 mx-auto mb-4"></div>
        <span class="text-gray-600">正在加载文章...</span>
      </div>
    </div>

    <!-- 文章内容 -->
    <div v-else-if="article" class="container mx-auto px-4 pt-8 pb-8 max-w-4xl">
      <article class="bg-white rounded-xl shadow-lg p-4 sm:p-6 md:p-8">
        <!-- 文章标题 -->
        <h1 class="text-xl sm:text-2xl md:text-3xl font-bold mb-4 sm:mb-6 text-gray-900 leading-tight">
          {{ article.title }}
        </h1>

        <!-- 文章元信息 -->
        <div class="flex flex-wrap items-center gap-2 sm:gap-3 text-xs sm:text-sm text-gray-600 mb-3">
          <div v-if="article.authorName" class="flex items-center gap-1.5 bg-blue-50 px-2 sm:px-3 py-1 sm:py-1.5 rounded-full">
            <font-awesome-icon icon="user" class="text-blue-600 text-xs sm:text-sm" />
            <span>{{ article.authorName }}</span>
          </div>

          <div v-if="article.category" class="flex items-center gap-1.5 bg-blue-50 px-2 sm:px-3 py-1 sm:py-1.5 rounded-full">
            <font-awesome-icon icon="tag" class="text-blue-600 text-xs sm:text-sm" />
            <span>{{ article.category }}</span>
          </div>
        </div>

        <!-- 时间信息和浏览量 -->
        <div class="flex flex-wrap items-center gap-2 sm:gap-3 text-xs sm:text-sm text-gray-500 mb-4 sm:mb-6 pb-4 sm:pb-6 border-b border-gray-200">
          <div class="flex items-center gap-1.5 bg-gray-50 px-2 sm:px-3 py-1 sm:py-1.5 rounded-full">
            <font-awesome-icon icon="calendar-days" class="text-blue-600 text-xs sm:text-sm" />
            <span>{{ formatDate(article.createTime) }}</span>
          </div>

          <div v-if="article.updateTime && article.updateTime !== article.createTime" class="flex items-center gap-1.5 bg-gray-50 px-2 sm:px-3 py-1 sm:py-1.5 rounded-full">
            <font-awesome-icon icon="clock" class="text-blue-600 text-xs sm:text-sm" />
            <span>{{ formatDate(article.updateTime) }}</span>
          </div>

          <div class="flex items-center gap-1.5 bg-gray-50 px-2 sm:px-3 py-1 sm:py-1.5 rounded-full">
            <font-awesome-icon icon="eye" class="text-blue-600 text-xs sm:text-sm" />
            <span>{{ article.viewCount }} 次浏览</span>
          </div>
        </div>

        <!-- 文章内容 -->
        <div class="prose prose-sm sm:prose-base md:prose-lg max-w-none">
          <!-- Markdown 渲染 -->
          <div
            v-if="article.contentType === ContentType.Markdown"
            v-html="renderedContent"
            class="markdown-body"
          ></div>

          <!-- HTML 内容 -->
          <div
            v-else
            v-html="article.content"
            class="html-content"
          ></div>
        </div>
      </article>
    </div>

    <!-- 返回顶部按钮 -->
    <button
      v-show="showBackToTop"
      @click="scrollToTop"
      class="fixed right-8 bottom-8 w-12 h-12 bg-blue-600 text-white rounded-full shadow-lg hover:bg-blue-700 transition-all duration-300 flex items-center justify-center"
      title="返回顶部"
    >
      <font-awesome-icon icon="chevron-up" class="text-xl" />
    </button>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { marked } from 'marked'
import NavBar from '@/components/NavBar.vue'
import { articleService } from '@/features/post/services/article.service'
import { formatDate } from '@/utils/dateFormatter'
import { ContentType } from '@/constants/enums/contentType'
import type { Article } from '@/features/post/types/article.type'

const route = useRoute()
const router = useRouter()

const article = ref<Article | null>(null)
const loading = ref(true)
const error = ref('')
const showBackToTop = ref(false)

// 渲染 Markdown 内容
const renderedContent = computed(() => {
  if (!article.value || article.value.contentType !== ContentType.Markdown) {
    return ''
  }
  try {
    return marked(article.value.content)
  } catch (err) {
    console.error('Markdown 渲染失败:', err)
    return article.value.content
  }
})

// 加载文章
const loadArticle = async () => {
  try {
    loading.value = true
    error.value = ''
    const id = route.params.id as string
    article.value = await articleService.fetchArticleById(id)
    
    // 异步增加浏览量，不阻塞页面渲染
    if (article.value) {
      articleService.incrementViewCount(id)
    }
  } catch (err: any) {
    console.error('加载文章失败:', err)
    error.value = err.response?.data?.message || '文章不存在或已被删除'
  } finally {
    loading.value = false
  }
}

// 滚动到顶部
const scrollToTop = () => {
  window.scrollTo({
    top: 0,
    behavior: 'smooth'
  })
}

// 监听滚动
const handleScroll = () => {
  showBackToTop.value = window.scrollY > 300
}

onMounted(() => {
  loadArticle()
  window.addEventListener('scroll', handleScroll)
})

onUnmounted(() => {
  window.removeEventListener('scroll', handleScroll)
})
</script>

<style scoped>
/* Markdown 样式 */
.markdown-body {
  @apply text-sm sm:text-base text-gray-800 leading-relaxed;
}

.markdown-body :deep(h1) {
  @apply text-xl sm:text-2xl md:text-3xl font-bold mt-8 mb-4 text-gray-900;
}

.markdown-body :deep(h2) {
  @apply text-lg sm:text-xl md:text-2xl font-bold mt-6 mb-3 text-gray-900;
}

.markdown-body :deep(h3) {
  @apply text-base sm:text-lg md:text-xl font-semibold mt-4 mb-2 text-gray-900;
}

.markdown-body :deep(h4) {
  @apply text-sm sm:text-base md:text-lg font-semibold mt-3 mb-2 text-gray-900;
}

.markdown-body :deep(p) {
  @apply mb-4 text-sm sm:text-base text-gray-700 leading-relaxed;
}

.markdown-body :deep(a) {
  @apply text-blue-600 hover:text-blue-800 underline;
}

.markdown-body :deep(ul),
.markdown-body :deep(ol) {
  @apply mb-4 ml-4 sm:ml-6 text-sm sm:text-base;
}

.markdown-body :deep(li) {
  @apply mb-2;
}

.markdown-body :deep(code) {
  @apply bg-gray-100 px-1.5 py-0.5 rounded text-xs sm:text-sm font-mono text-red-600;
}

.markdown-body :deep(pre) {
  @apply bg-gray-900 text-gray-100 p-3 sm:p-4 rounded-lg overflow-x-auto mb-4 text-xs sm:text-sm;
}

.markdown-body :deep(pre code) {
  @apply bg-transparent text-gray-100 p-0;
}

.markdown-body :deep(blockquote) {
  @apply border-l-4 border-blue-500 pl-3 sm:pl-4 italic text-gray-600 my-4 text-sm sm:text-base;
}

.markdown-body :deep(img) {
  @apply max-w-full h-auto rounded-lg my-4;
}

.markdown-body :deep(table) {
  @apply w-full border-collapse mb-4 text-xs sm:text-sm;
}

.markdown-body :deep(th),
.markdown-body :deep(td) {
  @apply border border-gray-300 px-2 sm:px-4 py-1.5 sm:py-2;
}

.markdown-body :deep(th) {
  @apply bg-gray-100 font-semibold;
}

/* HTML 内容样式 */
.html-content {
  @apply text-sm sm:text-base text-gray-800 leading-relaxed;
}

.html-content :deep(img) {
  @apply max-w-full h-auto rounded-lg my-4;
}

.html-content :deep(h1) {
  @apply text-xl sm:text-2xl md:text-3xl font-bold mt-8 mb-4;
}

.html-content :deep(h2) {
  @apply text-lg sm:text-xl md:text-2xl font-bold mt-6 mb-3;
}

.html-content :deep(h3) {
  @apply text-base sm:text-lg md:text-xl font-semibold mt-4 mb-2;
}

.html-content :deep(p) {
  @apply mb-4 text-sm sm:text-base leading-relaxed;
}
</style>
