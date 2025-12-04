<template>
  <div class="min-h-screen bg-base-100">
    <NavBar />
    <div class="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <!-- 页面标题 -->
      <div class="mb-8">
        <h1 class="text-3xl font-bold text-base-content mb-2">📝 提交文章</h1>
        <p class="text-base-content/60">填写文章信息，提交后将由管理员审核</p>
      </div>

      <!-- 表单卡片 -->
      <div class="bg-white rounded-2xl border-2 border-base-300 shadow-lg overflow-hidden">
        <!-- 文章信息区域 -->
        <div class="p-6 space-y-6">
          <!-- 标题预览 -->
          <div class="bg-gradient-to-r from-primary/5 to-secondary/5 rounded-xl p-4 border border-primary/20">
            <label class="block text-sm font-semibold text-base-content mb-2 flex items-center gap-2">
              <span>📌</span>
              <span>文章标题</span>
            </label>
            <div class="text-lg font-bold text-base-content">
              {{ title || '未设置标题' }}
            </div>
          </div>

          <!-- 分类选择 -->
          <div>
            <label class="block text-sm font-semibold text-base-content mb-3 flex items-center gap-2">
              <span>🏷️</span>
              <span>选择分类</span>
            </label>
            <select 
              v-model="selectedCategory" 
              class="select select-bordered w-full focus:border-primary focus:ring-2 focus:ring-primary/20"
            >
              <option value="">请选择文章分类</option>
              <option v-for="category in categories" :key="category.uuid" :value="category.name">
                {{ category.name }}
              </option>
            </select>
          </div>

          <!-- 文章统计信息 -->
          <div class="grid grid-cols-2 gap-4">
            <div class="bg-base-200/50 rounded-lg p-4">
              <div class="text-sm text-base-content/60 mb-1">编辑器类型</div>
              <div class="font-semibold text-base-content">
                {{ contentType === 'markdown' ? '📄 Markdown' : '✏️ 富文本' }}
              </div>
            </div>
            <div class="bg-base-200/50 rounded-lg p-4">
              <div class="text-sm text-base-content/60 mb-1">内容长度</div>
              <div class="font-semibold text-base-content">
                {{ content.length }} 字符
              </div>
            </div>
          </div>
        </div>

        <!-- 底部操作栏 -->
        <div class="bg-base-200/30 px-6 py-4 border-t-2 border-base-300 flex items-center justify-between">
          <div class="text-sm text-base-content/60">
            <span class="font-medium">提示：</span>
            文章提交后需要管理员审核
          </div>
          <div class="flex items-center gap-3">
            <button 
              @click="$router.push('/write')" 
              class="btn btn-ghost gap-2 hover:scale-105 transition-transform"
            >
              <font-awesome-icon icon="arrow-left" class="w-4 h-4" />
              返回编辑
            </button>
            <button 
              @click="submit" 
              :disabled="loading || !canSubmit" 
              class="btn btn-primary gap-2 hover:scale-105 transition-transform disabled:opacity-50"
            >
              <font-awesome-icon icon="paper-plane" class="w-4 h-4" />
              {{ loading ? '提交中...' : '确认提交' }}
            </button>
          </div>
        </div>
      </div>

      <!-- 提交须知 -->
      <div class="mt-6 bg-warning/10 rounded-xl p-4 border border-warning/30">
        <div class="flex items-start gap-3">
          <span class="text-2xl">⚠️</span>
          <div>
            <h3 class="font-semibold text-base-content mb-2">提交须知</h3>
            <ul class="text-sm text-base-content/70 space-y-1">
              <li>• 请确保文章内容符合社区规范</li>
              <li>• 文章提交后将进入审核队列，通常在24小时内完成审核</li>
              <li>• 审核通过后，文章将自动发布到网站</li>
            </ul>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import NavBar from '@/components/NavBar.vue'
import { categoryService } from '@/features/post/services/category.service'
import { articleService } from '@/features/post/services/article.service'
import type { Category } from '@/features/post/types/category.type'

const DRAFT_KEY = 'draft:write'
const title = ref('')
const content = ref('')
const contentType = ref<'markdown'|'html'>('markdown')
const categories = ref<Category[]>([])
const selectedCategory = ref('')
const loading = ref(false)

const canSubmit = computed(() => {
  return !!title.value.trim() && !!content.value.trim() && !!selectedCategory.value
})

const submit = async () => {
  if (!canSubmit.value) return
  try {
    loading.value = true
    const articleData: any = {
      title: title.value.trim(),
      content: content.value,
      contentType: contentType.value
    }
    
    const category = categories.value.find(c => c.name === selectedCategory.value)
    if (category) {
      articleData.categoryUuid = category.uuid
    }
    
    await articleService.createArticle(articleData)
    loading.value = false
    localStorage.removeItem(DRAFT_KEY)
    
    alert('文章提交成功！')
    window.location.href = '/'
  } catch (e) {
    loading.value = false
    alert('提交失败，请重试')
  }
}

onMounted(async () => {
  categories.value = await categoryService.fetchCategories()
  try {
    const raw = localStorage.getItem(DRAFT_KEY)
    if (raw) {
      const data = JSON.parse(raw)
      if (typeof data.title === 'string') title.value = data.title
      if (typeof data.content === 'string') content.value = data.content
      if (data.contentType === 'html' || data.contentType === 'markdown') contentType.value = data.contentType
    }
  } catch {}
})
</script>
