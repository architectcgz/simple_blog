<template>
  <div class="min-h-screen bg-gray-50">
    <NavBar />
    <div class="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <h1 class="text-3xl font-bold text-gray-900 mb-6">选择编辑器</h1>
      <div class="space-y-6">
        <div>
          <label for="title" class="block text-sm font-medium text-gray-700 mb-2">文章标题 *</label>
          <input
            id="title"
            v-model="title"
            type="text"
            required
            placeholder="请输入文章标题"
            class="w-full px-4 py-2 border border-gray-300 rounded-md focus:ring-blue-500 focus:border-blue-500"
          />
        </div>
        <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div class="bg-white rounded-xl border border-slate-200 p-6 shadow-sm">
            <h3 class="text-lg font-medium text-gray-900 mb-2">Markdown（Vditor）</h3>
            <p class="text-sm text-gray-600 mb-4">即时渲染、适合技术文档与代码。</p>
            <button
              @click="start('markdown')"
              :disabled="!title.trim()"
              class="px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed"
            >
              使用 Vditor
            </button>
          </div>
          <div class="bg-white rounded-xl border border-slate-200 p-6 shadow-sm">
            <h3 class="text-lg font-medium text-gray-900 mb-2">富文本（Tiptap）</h3>
            <p class="text-sm text-gray-600 mb-4">所见即所得，适合图文排版。</p>
            <button
              @click="start('rich')"
              :disabled="!title.trim()"
              class="px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed"
            >
              使用 Tiptap
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import NavBar from '@/components/NavBar.vue'

const router = useRouter()
const title = ref('')

const start = (type: 'markdown'|'rich') => {
  const q = new URLSearchParams({ title: title.value.trim() }).toString()
  router.push(type === 'markdown' ? `/write/md?${q}` : `/write/rich?${q}`)
}
</script>
