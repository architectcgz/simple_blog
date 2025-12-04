<template>
  <div class="min-h-screen bg-gray-50">
    <NavBar />
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
      <!-- 标题（共用）；分类在提交页选择 -->
      <div class="mb-4">
        <input v-model="title" type="text" placeholder="文章标题" class="w-full px-4 py-2 border border-gray-300 rounded-md focus:ring-blue-500 focus:border-blue-500" />
      </div>

      <!-- 编辑器区域（共用底部操作） -->
      <div class="border border-slate-200 rounded-xl overflow-hidden" style="height: calc(100vh - 220px)">
        <MarkdownEditor v-if="contentType==='markdown'" v-model:content="content" />
        <RichTextEditor v-else v-model:content="content" />
      </div>
    </div>

    <!-- 底部固定操作栏（取消/暂存/提交共用） -->
    <div class="fixed bottom-0 inset-x-0 bg-white border-t border-slate-200">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-3 flex items-center justify-between">
        <span class="text-sm text-gray-600">字数：{{ charCount }}</span>
        <div class="flex items-center gap-3">
          <button @click="saveDraft" class="px-3 py-2 border border-gray-300 rounded-md text-gray-700 hover:bg-gray-100">暂存到本地</button>
          <button @click="cancel" class="px-3 py-2 border border-gray-300 rounded-md text-gray-700 hover:bg-gray-100">取消</button>
          <button @click="gotoSubmit" :disabled="!title.trim() || !content.trim()" class="px-3 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:opacity-50">提交</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import NavBar from '@/components/NavBar.vue'
import MarkdownEditor from '@/features/editors/MarkdownEditor.vue'
import RichTextEditor from '@/features/editors/RichTextEditor.vue'
import { categoryService } from '@/features/post/services/category.service'
import type { Category } from '@/features/post/types/category.type'

const route = useRoute()
const router = useRouter()
const loading = ref(false)
const title = ref('')
const content = ref('')
const initialType = (route.query.type as string) || ''
const contentType = ref<'markdown'|'html'>(initialType === 'rich' ? 'html' : 'markdown')
const categories = ref<Category[]>([])
const DRAFT_KEY = 'draft:write'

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
  // 不在容器页内切换编辑器；类型由入口决定
})
</script>
