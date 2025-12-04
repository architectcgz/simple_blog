<template>
  <div class="min-h-screen bg-base-100">
    <NavBar />
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
      <!-- 美化的标题输入区域 -->
      <div class="mb-4 bg-white rounded-lg shadow-sm border-2 border-base-300 hover:border-primary/50 focus-within:border-primary focus-within:shadow-md transition-all duration-200">
        <div class="relative">
          <input 
            v-model="title" 
            type="text" 
            placeholder="请输入文章标题..." 
            maxlength="30"
            class="w-full px-4 py-2 text-base font-medium bg-transparent border-none focus:outline-none focus:ring-0 placeholder-base-content/40 transition-all"
          />
          <span class="absolute right-4 top-1/2 -translate-y-1/2 text-xs text-base-content/50 pointer-events-none select-none">
            {{ title.length }}/30
          </span>
        </div>
      </div>
      
      <!-- 编辑器区域 -->
      <div class="bg-white border-2 border-base-300 rounded-2xl overflow-hidden shadow-sm" style="height: calc(100vh - 240px)">
        <MarkdownEditor v-if="contentType==='markdown'" v-model:content="content" />
        <RichTextEditor v-else v-model:content="content" />
      </div>
    </div>
    <!-- 底部操作栏 -->
    <div class="fixed bottom-0 inset-x-0 bg-base-100/95 backdrop-blur-sm border-t-2 border-base-300 shadow-lg">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex items-center justify-between">
        <div class="flex items-center gap-4">
          <span class="text-sm font-medium text-base-content/70">
            📝 字数：<span class="text-primary font-semibold">{{ charCount }}</span>
          </span>
        </div>
        <div class="flex items-center gap-3">
          <button 
            @click="saveDraft" 
            class="btn btn-sm btn-outline btn-primary gap-2 hover:scale-105 transition-transform"
          >
            <font-awesome-icon icon="save" class="w-4 h-4" />
            暂存草稿
          </button>
          <button 
            @click="cancel" 
            class="btn btn-sm btn-ghost gap-2 hover:scale-105 transition-transform"
          >
            <font-awesome-icon icon="times" class="w-4 h-4" />
            取消
          </button>
          <button 
            @click="gotoSubmit" 
            :disabled="!title.trim() || !content.trim()" 
            class="btn btn-sm btn-primary gap-2 hover:scale-105 transition-transform disabled:opacity-50 disabled:cursor-not-allowed"
          >
            <font-awesome-icon icon="paper-plane" class="w-4 h-4" />
            发布文章
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import NavBar from '@/components/NavBar.vue'
import MarkdownEditor from '@/features/editors/MarkdownEditor.vue'
import RichTextEditor from '@/features/editors/RichTextEditor.vue'
import { categoryService } from '@/features/post/services/category.service'
import type { Category } from '../types/category.type'

const route = useRoute()
const router = useRouter()
const loading = ref(false)
const title = ref('')
const content = ref('')
const initialType = (route.query.type as string) || ''
const contentType = ref<'markdown'|'html'>(initialType === 'rich' ? 'html' : 'markdown')
const categories = ref<Category[]>([])
const DRAFT_KEY = 'draft:write'

// 监听路由参数变化，切换编辑器类型
watch(() => route.query.type, (newType) => {
  if (newType) {
    contentType.value = newType === 'rich' ? 'html' : 'markdown'
  }
})

const charCount = computed(() => {
  if (contentType.value === 'html') {
    const text = content.value.replace(/<[^>]*>/g, '').replace(/\s+/g, '')
    return text.length
  }
  return content.value.replace(/\s+/g, '').length
})

const saveDraft = () => {
  const payload = {
    title: title.value.trim(),
    content: content.value,
    contentType: contentType.value,
    updatedAt: Date.now()
  }
  localStorage.setItem(DRAFT_KEY, JSON.stringify(payload))
  alert('已暂存到本地')
}

const cancel = () => { router.push('/') }

const gotoSubmit = () => {
  const payload = {
    title: title.value.trim(),
    content: content.value,
    contentType: contentType.value,
    updatedAt: Date.now()
  }
  localStorage.setItem(DRAFT_KEY, JSON.stringify(payload))
  router.push('/write/submit')
}

onMounted(async () => {
  categories.value = await categoryService.fetchCategories()
  
  // 从localStorage恢复草稿数据
  try {
    const draftStr = localStorage.getItem(DRAFT_KEY)
    if (draftStr) {
      const draft = JSON.parse(draftStr)
      if (draft.title) title.value = draft.title
      if (draft.content) content.value = draft.content
      if (draft.contentType) {
        contentType.value = draft.contentType
      }
    }
  } catch (error) {
    console.error('恢复草稿失败:', error)
  }
})
</script>
