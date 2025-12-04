<template>
  <div class="min-h-screen bg-gray-50">
    <NavBar />
    <div class="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <h1 class="text-2xl font-bold text-gray-900 mb-6">提交文章</h1>
      <div class="bg-white rounded-xl border border-slate-200 p-6 shadow-sm space-y-4">
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">标题</label>
          <input v-model="title" type="text" class="w-full px-4 py-2 border border-gray-300 rounded-md" />
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">选择分类</label>
          <select v-model="selectedCategory" class="w-full px-4 py-2 border border-gray-300 rounded-md">
            <option value="">选择分类</option>
            <option v-for="c in categories" :key="c.uuid" :value="c.name">{{ c.name }}</option>
          </select>
        </div>
        <div class="flex items-center justify-end gap-3 pt-2">
          <button @click="$router.push('/write')" class="px-3 py-2 border border-gray-300 rounded-md text-gray-700 hover:bg-gray-100">返回编辑</button>
          <button @click="submit" :disabled="loading || !canSubmit" class="px-3 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:opacity-50">确认提交</button>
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
import { ContentType } from '@/constants/enums/contentType'
import type { Category } from '@/features/post/types/category.type'

const DRAFT_KEY = 'draft:write'
const title = ref('')
const content = ref('')
const contentType = ref<ContentType>(ContentType.Markdown)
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
    const category = categories.value.find(c => c.name === selectedCategory.value)
    const articleData = {
      title: title.value.trim(),
      content: content.value,
      contentType: contentType.value,
      categoryId: category?.uuid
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
