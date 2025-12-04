<template>
  <div class="min-h-screen bg-white">
    <div class="fixed inset-0 z-40">
      <div v-if="editorLoading" class="absolute inset-0 bg-white/70 backdrop-blur-sm flex items-center justify-center">
        <div class="animate-spin rounded-full h-10 w-10 border-2 border-blue-600 border-t-transparent"></div>
        <span class="ml-3 text-gray-600">编辑器加载中...</span>
      </div>
      <div class="flex flex-col h-full">
        <div class="flex items-center justify-between px-4 py-3 border-b border-slate-200 bg-gray-50">
          <input v-model="title" type="text" placeholder="文章标题" class="flex-1 mr-4 px-3 py-2 border border-gray-300 rounded-md" />
          <div class="flex items-center space-x-2">
            <button @click="$router.push('/')" class="px-3 py-2 border border-gray-300 rounded-md text-gray-700 hover:bg-gray-100">取消</button>
            <button @click="submit" :disabled="loading" class="px-3 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:opacity-50">提交</button>
          </div>
        </div>
        <div class="flex items-center gap-2 px-4 py-2 border-b border-gray-200 bg-gray-50">
          <button type="button" @click="execHeading(1)" :class="btn('heading',1)">H1</button>
          <button type="button" @click="execHeading(2)" :class="btn('heading',2)">H2</button>
          <button type="button" @click="execHeading(3)" :class="btn('heading',3)">H3</button>
          <button type="button" @click="execBold" :class="btn('bold')">B</button>
          <button type="button" @click="execItalic" :class="btn('italic')">I</button>
          <button type="button" @click="execStrike" :class="btn('strike')">S</button>
          <button type="button" @click="execBullet" :class="btn('bulletList')">• 列表</button>
          <button type="button" @click="execOrdered" :class="btn('orderedList')">1. 列表</button>
          <button type="button" @click="execCodeBlock" :class="btn('codeBlock')">代码块</button>
          <button type="button" @click="execBlockquote" :class="btn('blockquote')">引用</button>
          <span class="flex-1"></span>
          <button type="button" @click="execUndo" class="px-2 py-1 text-sm rounded bg-white text-gray-700 hover:bg-gray-100 border border-gray-300">撤销</button>
          <button type="button" @click="execRedo" class="px-2 py-1 text-sm rounded bg-white text-gray-700 hover:bg-gray-100 border border-gray-300">重做</button>
        </div>
        <div class="flex-1">
          <div ref="editorEl" class="h-full p-4"></div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { Editor } from '@tiptap/core'
import StarterKit from '@tiptap/starter-kit'
import Placeholder from '@tiptap/extension-placeholder'
import { articleService } from '@/features/post/services/article.service'
import { ContentType } from '@/constants/enums/contentType'

const route = useRoute()
const router = useRouter()
const title = ref((route.query.title as string) || '')
const loading = ref(false)
const editorLoading = ref(true)
const editorEl = ref<HTMLElement>()
const tiptapEditor = ref<Editor | null>(null)

const initEditor = () => {
  if (editorEl.value) {
    tiptapEditor.value = new Editor({
      element: editorEl.value,
      extensions: [
        StarterKit.configure({ heading: { levels: [1,2,3,4,5,6] } }),
        Placeholder.configure({ placeholder: '开始编写你的文章...' })
      ],
      content: '<p></p>',
      onCreate: () => { editorLoading.value = false }
    })
  }
}

const submit = async () => {
  const content = tiptapEditor.value?.getHTML() || ''
  if (!title.value.trim() || !content.trim()) {
    alert('请填写标题与内容')
    return
  }
  try {
    loading.value = true
    await articleService.createArticle({
      title: title.value.trim(),
      content,
      contentType: ContentType.Html
    })
    loading.value = false
    alert('文章提交成功！')
    router.push('/')
  // eslint-disable-next-line @typescript-eslint/no-unused-vars
  } catch (e) {
    loading.value = false
    alert('提交失败，请重试')
  }
}

const btn = (name: string, level?: 1 | 2 | 3 | 4 | 5 | 6) => {
  const active = level ? tiptapEditor.value?.isActive(name as never, { level }) : tiptapEditor.value?.isActive(name as never)
  return [
    'px-2 py-1 text-sm rounded',
    active ? 'bg-blue-600 text-white' : 'bg-white text-gray-700 hover:bg-gray-100 border border-gray-300'
  ]
}

const execHeading = (level: 1 | 2 | 3 | 4 | 5 | 6) => tiptapEditor.value?.chain().focus().toggleHeading({ level }).run()
const execBold = () => tiptapEditor.value?.chain().focus().toggleBold().run()
const execItalic = () => tiptapEditor.value?.chain().focus().toggleItalic().run()
const execStrike = () => tiptapEditor.value?.chain().focus().toggleStrike().run()
const execBullet = () => tiptapEditor.value?.chain().focus().toggleBulletList().run()
const execOrdered = () => tiptapEditor.value?.chain().focus().toggleOrderedList().run()
const execCodeBlock = () => tiptapEditor.value?.chain().focus().toggleCodeBlock().run()
const execBlockquote = () => tiptapEditor.value?.chain().focus().toggleBlockquote().run()
const execUndo = () => tiptapEditor.value?.chain().focus().undo().run()
const execRedo = () => tiptapEditor.value?.chain().focus().redo().run()

onMounted(() => { initEditor() })
onUnmounted(() => { tiptapEditor.value?.destroy() })
</script>
