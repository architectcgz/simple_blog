<template>
  <div class="min-h-screen bg-gray-50">
    <NavBar />
    
    <div class="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <!-- 页面标题 -->
      <div class="mb-8">
        <h1 class="text-3xl font-bold text-gray-900 mb-2">写文章</h1>
        <p class="text-gray-600">分享你的知识和经验</p>
      </div>

      <!-- 编辑器类型选择 -->
      <div class="mb-6">
        <div class="flex space-x-4">
          <button
            @click="editorType = 'markdown'"
            :class="[
              'px-4 py-2 rounded-md font-medium transition-colors',
              editorType === 'markdown'
                ? 'bg-blue-600 text-white'
                : 'bg-white text-gray-700 hover:bg-gray-50 border border-gray-300'
            ]"
          >
            Markdown 编辑器
          </button>
          <button
            @click="editorType = 'richtext'"
            :class="[
              'px-4 py-2 rounded-md font-medium transition-colors',
              editorType === 'richtext'
                ? 'bg-blue-600 text-white'
                : 'bg-white text-gray-700 hover:bg-gray-50 border border-gray-300'
            ]"
          >
            富文本编辑器
          </button>
        </div>
      </div>

      <!-- 文章表单 -->
      <form @submit.prevent="submitArticle" class="space-y-6">
        <!-- 标题输入 -->
        <div>
          <label for="title" class="block text-sm font-medium text-gray-700 mb-2">
            文章标题 *
          </label>
          <input
            id="title"
            v-model="article.title"
            type="text"
            required
            placeholder="请输入文章标题"
            class="w-full px-4 py-2 border border-gray-300 rounded-md focus:ring-blue-500 focus:border-blue-500"
          />
        </div>

        <!-- 分类选择/创建 -->
        <div>
          <label for="category" class="block text-sm font-medium text-gray-700 mb-2">
            文章分类 *
          </label>
          <select
            id="category"
            v-model="selectedCategory"
            required
            class="w-full px-4 py-2 border border-gray-300 rounded-md focus:ring-blue-500 focus:border-blue-500"
          >
            <option value="">请选择分类</option>
            <option v-for="category in categories" :key="category.uuid" :value="category.name">
              {{ category.name }}
            </option>
          </select>
        </div>

        <!-- 编辑器区域 -->
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-2">
            文章内容 *
          </label>
          
          <!-- Markdown编辑器 -->
          <div v-if="editorType === 'markdown'" class="relative border border-gray-300 rounded-md overflow-hidden">
            <div v-if="editorLoading" class="absolute inset-0 bg-white/70 backdrop-blur-sm flex items-center justify-center z-10">
              <div class="animate-spin rounded-full h-10 w-10 border-2 border-blue-600 border-t-transparent"></div>
              <span class="ml-3 text-gray-600">编辑器加载中...</span>
            </div>
            <div ref="markdownEditor" class="min-h-96"></div>
          </div>
          
          <!-- 富文本编辑器 -->
          <div v-else-if="editorType === 'richtext'" class="relative border border-gray-300 rounded-md overflow-hidden">
            <div v-if="editorLoading" class="absolute inset-0 bg-white/70 backdrop-blur-sm flex items-center justify-center z-10">
              <div class="animate-spin rounded-full h-10 w-10 border-2 border-blue-600 border-t-transparent"></div>
              <span class="ml-3 text-gray-600">编辑器加载中...</span>
            </div>
            <div class="flex flex-wrap items-center gap-2 p-2 border-b border-gray-200 bg-gray-50">
              <button type="button" @click="execHeading(1)" :class="['px-2 py-1 text-sm rounded', tiptapEditor?.isActive('heading', { level: 1 }) ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 hover:bg-gray-100 border border-gray-300']">H1</button>
              <button type="button" @click="execHeading(2)" :class="['px-2 py-1 text-sm rounded', tiptapEditor?.isActive('heading', { level: 2 }) ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 hover:bg-gray-100 border border-gray-300']">H2</button>
              <button type="button" @click="execHeading(3)" :class="['px-2 py-1 text-sm rounded', tiptapEditor?.isActive('heading', { level: 3 }) ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 hover:bg-gray-100 border border-gray-300']">H3</button>
    <button type="button" @click="execBold" :class="['px-2 py-1 text-sm rounded', tiptapEditor?.isActive('bold') ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 hover:bg-gray-100 border border-gray-300']">B</button>
    <button type="button" @click="execItalic" :class="['px-2 py-1 text-sm rounded', tiptapEditor?.isActive('italic') ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 hover:bg-gray-100 border border-gray-300']">I</button>
    <button type="button" @click="execStrike" :class="['px-2 py-1 text-sm rounded', tiptapEditor?.isActive('strike') ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 hover:bg-gray-100 border border-gray-300']">S</button>
    <button type="button" @click="execBullet" :class="['px-2 py-1 text-sm rounded', tiptapEditor?.isActive('bulletList') ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 hover:bg-gray-100 border border-gray-300']">• 列表</button>
    <button type="button" @click="execOrdered" :class="['px-2 py-1 text-sm rounded', tiptapEditor?.isActive('orderedList') ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 hover:bg-gray-100 border border-gray-300']">1. 列表</button>
    <button type="button" @click="execCodeBlock" :class="['px-2 py-1 text-sm rounded', tiptapEditor?.isActive('codeBlock') ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 hover:bg-gray-100 border border-gray-300']">代码块</button>
    <button type="button" @click="execBlockquote" :class="['px-2 py-1 text-sm rounded', tiptapEditor?.isActive('blockquote') ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 hover:bg-gray-100 border border-gray-300']">引用</button>
    <span class="flex-1"></span>
    <button type="button" @click="execUndo" class="px-2 py-1 text-sm rounded bg-white text-gray-700 hover:bg-gray-100 border border-gray-300">撤销</button>
    <button type="button" @click="execRedo" class="px-2 py-1 text-sm rounded bg-white text-gray-700 hover:bg-gray-100 border border-gray-300">重做</button>
  </div>
            <div ref="richtextEditor" class="min-h-96 p-4"></div>
          </div>
        </div>

        <!-- 提交按钮 -->
        <div class="flex justify-end space-x-4">
          <button
            type="button"
            @click="$router.push('/')"
            class="px-6 py-2 border border-gray-300 rounded-md text-gray-700 hover:bg-gray-50 transition-colors"
          >
            取消
          </button>
          <button
            type="submit"
            :disabled="loading"
            class="px-6 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
          >
            <span v-if="loading">
              <svg class="animate-spin -ml-1 mr-3 h-5 w-5 text-white inline" fill="none" viewBox="0 0 24 24">
                <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
              </svg>
              提交中...
            </span>
            <span v-else>提交审核</span>
          </button>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted, watch } from 'vue'
import { useRouter } from 'vue-router'
import NavBar from '@/components/NavBar.vue'
import { articleService } from '@/features/post/services/article.service'
import { categoryService } from '@/features/post/services/category.service'
import { ContentType } from '@/constants/enums/contentType'
import type { Category } from '@/features/post/types/category.type'
import { useAuthStore } from '@/features/auth/stores/auth.store'
import Vditor from 'vditor'
import 'vditor/dist/index.css'
import { Editor } from '@tiptap/core'
import StarterKit from '@tiptap/starter-kit'
import Placeholder from '@tiptap/extension-placeholder'
import { marked } from 'marked'

const router = useRouter()
const authStore = useAuthStore()
const loading = ref(false)
const editorLoading = ref(true)
const categories = ref<Category[]>([])

const editorType = ref<'markdown' | 'richtext'>('markdown')
const markdownEditor = ref<HTMLElement>()
const richtextEditor = ref<HTMLElement>()
const vditorInstance = ref<Vditor | null>(null)
const tiptapEditor = ref<Editor | null>(null)
const DRAFT_KEY = 'draft:write'

const article = ref({
  title: '',
  content: '',
  contentType: 'markdown' as 'markdown' | 'html',
  category: ''
})

const selectedCategory = ref('')

const initMarkdownEditor = () => {
  if (markdownEditor.value) {
    vditorInstance.value = new Vditor(markdownEditor.value, {
      height: 400,
      placeholder: '开始编写你的文章...',
      cdn: '/vditor',
      cache: { enable: true, id: 'write-vditor-cache' },
      toolbar: [
        'emoji',
        'headings',
        'bold',
        'italic',
        'strike',
        'link',
        'list',
        'ordered-list',
        'check',
        'outdent',
        'indent',
        'quote',
        'line',
        'code',
        'inline-code',
        'insert-before',
        'insert-after',
        'undo',
        'redo',
        'upload',
        'edit-mode'
      ],
      mode: 'ir',
      counter: {
        enable: true,
        type: 'text'
      },
      tab: '\t',
      typewriterMode: true,
      input: (value: string) => {
        saveDraft(value)
      },
      after: () => {
        editorLoading.value = false
      }
    })
  }
}

const initRichTextEditor = () => {
  if (richtextEditor.value) {
    tiptapEditor.value = new Editor({
      element: richtextEditor.value,
      extensions: [
        StarterKit.configure({
          heading: {
            levels: [1, 2, 3, 4, 5, 6]
          }
        }),
        Placeholder.configure({
          placeholder: '开始编写你的文章...'
        })
      ],
      content: '<p></p>',
      onUpdate: ({ editor }) => {
        saveDraft(editor.getHTML())
      },
      onCreate: () => {
        editorLoading.value = false
      }
    })
  }
}

const getEditorContent = (): string => {
  if (editorType.value === 'markdown' && vditorInstance.value) {
    return vditorInstance.value.getValue()
  } else if (editorType.value === 'richtext' && tiptapEditor.value) {
    return tiptapEditor.value.getHTML()
  }
  return ''
}

const saveDraft = (content: string) => {
  const payload = {
    title: article.value.title,
    selectedCategory: selectedCategory.value,
    editorType: editorType.value,
    content
  }
  localStorage.setItem(DRAFT_KEY, JSON.stringify(payload))
}

const restoreDraft = () => {
  try {
    const raw = localStorage.getItem(DRAFT_KEY)
    if (!raw) return
    const data = JSON.parse(raw)
    if (typeof data.title === 'string') article.value.title = data.title
    if (typeof data.selectedCategory === 'string') selectedCategory.value = data.selectedCategory
    if (typeof data.content === 'string') {
      if (editorType.value === 'markdown') {
        vditorInstance.value?.setValue(data.content)
      } else {
        tiptapEditor.value?.commands.setContent(data.content)
      }
    }
  } catch {}
}

// 提交文章
const submitArticle = async () => {
  // 检查登录状态
  if (!authStore.isLoggedIn) {
    if (confirm('您还未登录，需要先登录才能发布文章。是否前往登录页面？')) {
      router.push('/login')
    }
    return
  }

  // 检查是否为管理员身份（从JWT token中解析）
  if (authStore.isAdmin) {
    alert('请使用用户账号发表文章\n\n管理员账号仅用于审核和管理，不能直接发表文章。')
    return
  }

  const content = getEditorContent()
  
  if (!content.trim()) {
    alert('请输入文章内容')
    return
  }
  
  if (!selectedCategory.value) {
    alert('请选择文章分类')
    return
  }
  
  try {
    const category = categories.value.find(c => c.name === selectedCategory.value)
    const articleData = {
      title: article.value.title,
      content: content,
      contentType: editorType.value === 'markdown' ? ContentType.Markdown : ContentType.Html,
      categoryUuid: category?.uuid
    }
    
    loading.value = true
    await articleService.createArticle(articleData)
    loading.value = false
    
    // 显示成功消息
    alert('文章提交成功！请等待管理员审核。')
    
    // 返回首页
    router.push('/')
  } catch (error) {
    console.error('Failed to submit article:', error)
    alert('提交失败，请重试')
  }
}

onMounted(async () => {
  categories.value = await categoryService.fetchCategories()
  
  setTimeout(() => {
    if (editorType.value === 'markdown') {
      editorLoading.value = true
      initMarkdownEditor()
    } else {
      editorLoading.value = true
      initRichTextEditor()
    }
    restoreDraft()
  }, 100)
})

onUnmounted(() => {
  if (vditorInstance.value) {
    vditorInstance.value.destroy()
  }
  if (tiptapEditor.value) {
    tiptapEditor.value.destroy()
  }
})

watch(editorType, (next) => {
  if (next === 'markdown') {
    editorLoading.value = true
    if (!vditorInstance.value) {
      initMarkdownEditor()
    }
  } else {
    editorLoading.value = true
    if (!tiptapEditor.value) {
      initRichTextEditor()
    }
    const md = vditorInstance.value?.getValue() || ''
    if (md.trim()) {
      const html = marked(md)
      tiptapEditor.value?.commands.setContent(html)
    }
  }
})

const execHeading = (level: 1 | 2 | 3 | 4 | 5 | 6) => {
  tiptapEditor.value?.chain().focus().toggleHeading({ level }).run()
}
const execBold = () => {
  tiptapEditor.value?.chain().focus().toggleBold().run()
}
const execItalic = () => {
  tiptapEditor.value?.chain().focus().toggleItalic().run()
}
const execStrike = () => {
  tiptapEditor.value?.chain().focus().toggleStrike().run()
}
const execBullet = () => {
  tiptapEditor.value?.chain().focus().toggleBulletList().run()
}
const execOrdered = () => {
  tiptapEditor.value?.chain().focus().toggleOrderedList().run()
}
const execCodeBlock = () => {
  tiptapEditor.value?.chain().focus().toggleCodeBlock().run()
}
const execBlockquote = () => {
  tiptapEditor.value?.chain().focus().toggleBlockquote().run()
}
const execUndo = () => {
  tiptapEditor.value?.chain().focus().undo().run()
}
const execRedo = () => {
  tiptapEditor.value?.chain().focus().redo().run()
}
</script>

<style>
/* Vditor 编辑器光标样式 */
.vditor-ir,
.vditor-wysiwyg,
.vditor-sv {
  cursor: text !important;
}

.vditor-ir pre,
.vditor-wysiwyg pre,
.vditor-sv pre {
  cursor: text !important;
}

.vditor-ir .vditor-reset,
.vditor-wysiwyg .vditor-reset,
.vditor-sv .vditor-reset {
  cursor: text !important;
}

/* TipTap 编辑器光标样式 */
.ProseMirror {
  cursor: text !important;
}

.ProseMirror p,
.ProseMirror h1,
.ProseMirror h2,
.ProseMirror h3,
.ProseMirror h4,
.ProseMirror h5,
.ProseMirror h6 {
  cursor: text !important;
}
</style>
