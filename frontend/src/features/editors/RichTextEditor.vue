<template>
  <div class="rich-text-editor flex flex-col h-full">
    <div v-if="loading" class="absolute inset-0 bg-white/70 backdrop-blur-sm flex items-center justify-center z-10">
      <div class="animate-spin rounded-full h-10 w-10 border-2 border-blue-600 border-t-transparent"></div>
      <span class="ml-3 text-gray-600">编辑器加载中...</span>
    </div>
    
    <!-- 工具栏 -->
    <div v-if="editor" class="toolbar-container border-b border-base-300 bg-base-200 px-4 py-2">
      <div class="toolbar flex flex-wrap items-center gap-1">
        <!-- 文本样式 -->
        <div class="toolbar-group flex items-center gap-1 border-r border-base-300 pr-2">
          <button @click="editor.chain().focus().toggleBold().run()" 
                  :class="{ 'bg-primary text-white': editor.isActive('bold') }"
                  class="btn btn-xs btn-ghost" title="加粗">
            <font-awesome-icon icon="bold" />
          </button>
          <button @click="editor.chain().focus().toggleItalic().run()"
                  :class="{ 'bg-primary text-white': editor.isActive('italic') }"
                  class="btn btn-xs btn-ghost" title="斜体">
            <font-awesome-icon icon="italic" />
          </button>
          <button @click="editor.chain().focus().toggleUnderline().run()"
                  :class="{ 'bg-primary text-white': editor.isActive('underline') }"
                  class="btn btn-xs btn-ghost" title="下划线">
            <font-awesome-icon icon="underline" />
          </button>
          <button @click="editor.chain().focus().toggleStrike().run()"
                  :class="{ 'bg-primary text-white': editor.isActive('strike') }"
                  class="btn btn-xs btn-ghost" title="删除线">
            <font-awesome-icon icon="strikethrough" />
          </button>
        </div>

        <!-- 标题 -->
        <div class="toolbar-group flex items-center gap-1 border-r border-base-300 pr-2">
          <select class="select select-xs bg-base-200 border-base-300 min-w-[80px]" @change="setHeading($event)">
            <option value="">正文</option>
            <option value="1">标题 1</option>
            <option value="2">标题 2</option>
            <option value="3">标题 3</option>
            <option value="4">标题 4</option>
            <option value="5">标题 5</option>
            <option value="6">标题 6</option>
          </select>
        </div>

        <!-- 对齐 -->
        <div class="toolbar-group flex items-center gap-1 border-r border-base-300 pr-2">
          <button @click="editor.chain().focus().setTextAlign('left').run()"
                  :class="{ 'bg-primary text-white': editor.isActive({ textAlign: 'left' }) }"
                  class="btn btn-xs btn-ghost" title="左对齐">
            <font-awesome-icon icon="align-left" />
          </button>
          <button @click="editor.chain().focus().setTextAlign('center').run()"
                  :class="{ 'bg-primary text-white': editor.isActive({ textAlign: 'center' }) }"
                  class="btn btn-xs btn-ghost" title="居中">
            <font-awesome-icon icon="align-center" />
          </button>
          <button @click="editor.chain().focus().setTextAlign('right').run()"
                  :class="{ 'bg-primary text-white': editor.isActive({ textAlign: 'right' }) }"
                  class="btn btn-xs btn-ghost" title="右对齐">
            <font-awesome-icon icon="align-right" />
          </button>
          <button @click="editor.chain().focus().setTextAlign('justify').run()"
                  :class="{ 'bg-primary text-white': editor.isActive({ textAlign: 'justify' }) }"
                  class="btn btn-xs btn-ghost" title="两端对齐">
            <font-awesome-icon icon="align-justify" />
          </button>
        </div>

        <!-- 列表 -->
        <div class="toolbar-group flex items-center gap-1 border-r border-base-300 pr-2">
          <button @click="editor.chain().focus().toggleBulletList().run()"
                  :class="{ 'bg-primary text-white': editor.isActive('bulletList') }"
                  class="btn btn-xs btn-ghost" title="无序列表">
            <font-awesome-icon icon="list-ul" />
          </button>
          <button @click="editor.chain().focus().toggleOrderedList().run()"
                  :class="{ 'bg-primary text-white': editor.isActive('orderedList') }"
                  class="btn btn-xs btn-ghost" title="有序列表">
            <font-awesome-icon icon="list-ol" />
          </button>
        </div>

        <!-- 引用和代码 -->
        <div class="toolbar-group flex items-center gap-1 border-r border-base-300 pr-2">
          <button @click="editor.chain().focus().toggleBlockquote().run()"
                  :class="{ 'bg-primary text-white': editor.isActive('blockquote') }"
                  class="btn btn-xs btn-ghost" title="引用">
            <font-awesome-icon icon="quote-left" />
          </button>
          <button @click="editor.chain().focus().toggleCode().run()"
                  :class="{ 'bg-primary text-white': editor.isActive('code') }"
                  class="btn btn-xs btn-ghost" title="行内代码">
            <font-awesome-icon icon="code" />
          </button>
          <button @click="editor.chain().focus().toggleCodeBlock().run()"
                  :class="{ 'bg-primary text-white': editor.isActive('codeBlock') }"
                  class="btn btn-xs btn-ghost" title="代码块">
            <font-awesome-icon icon="file-code" />
          </button>
        </div>

        <!-- 插入 -->
        <div class="toolbar-group flex items-center gap-1 border-r border-base-300 pr-2">
          <button @click="insertLink" class="btn btn-xs btn-ghost" title="插入链接">
            <font-awesome-icon icon="link" />
          </button>
          <button @click="insertImage" class="btn btn-xs btn-ghost" title="插入图片">
            <font-awesome-icon icon="image" />
          </button>
          <button @click="insertTable" class="btn btn-xs btn-ghost" title="插入表格">
            <font-awesome-icon icon="table" />
          </button>
          <button @click="editor.chain().focus().setHorizontalRule().run()" class="btn btn-xs btn-ghost" title="分隔线">
            <font-awesome-icon icon="minus" />
          </button>
        </div>

        <!-- 表格操作 -->
        <div v-if="editor.isActive('table')" class="toolbar-group flex items-center gap-1 border-r border-base-300 pr-2">
          <button @click="editor.chain().focus().addColumnBefore().run()" class="btn btn-xs btn-ghost" title="在左侧插入列">
            <font-awesome-icon icon="plus" />
            <span class="text-xs ml-1">←列</span>
          </button>
          <button @click="editor.chain().focus().addColumnAfter().run()" class="btn btn-xs btn-ghost" title="在右侧插入列">
            <span class="text-xs mr-1">列→</span>
            <font-awesome-icon icon="plus" />
          </button>
          <button @click="editor.chain().focus().deleteColumn().run()" class="btn btn-xs btn-ghost" title="删除当前列">
            <font-awesome-icon icon="times" />
            <span class="text-xs ml-1">列</span>
          </button>
          <button @click="editor.chain().focus().addRowBefore().run()" class="btn btn-xs btn-ghost" title="在上方插入行">
            <font-awesome-icon icon="plus" />
            <span class="text-xs ml-1">↑行</span>
          </button>
          <button @click="editor.chain().focus().addRowAfter().run()" class="btn btn-xs btn-ghost" title="在下方插入行">
            <span class="text-xs mr-1">行↓</span>
            <font-awesome-icon icon="plus" />
          </button>
          <button @click="editor.chain().focus().deleteRow().run()" class="btn btn-xs btn-ghost" title="删除当前行">
            <font-awesome-icon icon="times" />
            <span class="text-xs ml-1">行</span>
          </button>
          <button @click="editor.chain().focus().deleteTable().run()" class="btn btn-xs btn-error text-white" title="删除整个表格">
            <font-awesome-icon icon="trash" />
            <span class="text-xs ml-1">表格</span>
          </button>
        </div>

        <!-- 撤销/重做 -->
        <div class="toolbar-group flex items-center gap-1">
          <button @click="editor.chain().focus().undo().run()"
                  :disabled="!editor.can().undo()"
                  class="btn btn-xs btn-ghost" title="撤销">
            <font-awesome-icon icon="undo" />
          </button>
          <button @click="editor.chain().focus().redo().run()"
                  :disabled="!editor.can().redo()"
                  class="btn btn-xs btn-ghost" title="重做">
            <font-awesome-icon icon="redo" />
          </button>
        </div>
      </div>
    </div>

    <!-- 编辑器内容 -->
    <div class="flex-1 overflow-auto p-4">
      <editor-content v-if="editor" :editor="editor" class="prose max-w-none" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted, watch } from 'vue'
import { Editor, EditorContent } from '@tiptap/vue-3'
import StarterKit from '@tiptap/starter-kit'
import Underline from '@tiptap/extension-underline'
import TextAlign from '@tiptap/extension-text-align'
import Link from '@tiptap/extension-link'
import Image from '@tiptap/extension-image'
import { Table, TableCell, TableHeader, TableRow } from '@tiptap/extension-table'
import { createLowlight } from 'lowlight'
import CodeBlockLowlight from '@tiptap/extension-code-block-lowlight'
import Heading from '@tiptap/extension-heading'
import javascript from 'highlight.js/lib/languages/javascript'
import typescript from 'highlight.js/lib/languages/typescript'
import python from 'highlight.js/lib/languages/python'
import java from 'highlight.js/lib/languages/java'
import cpp from 'highlight.js/lib/languages/cpp'
import css from 'highlight.js/lib/languages/css'
import xml from 'highlight.js/lib/languages/xml'
import json from 'highlight.js/lib/languages/json'
import bash from 'highlight.js/lib/languages/bash'
import sql from 'highlight.js/lib/languages/sql'

const props = defineProps<{ content: string }>()
const emit = defineEmits<{ (e: 'update:content', v: string): void }>()

const editor = ref<Editor>()
const loading = ref(true)

onMounted(() => {
  const lowlight = createLowlight()
  lowlight.register('javascript', javascript)
  lowlight.register('typescript', typescript)
  lowlight.register('python', python)
  lowlight.register('java', java)
  lowlight.register('cpp', cpp)
  lowlight.register('css', css)
  lowlight.register('html', xml)
  lowlight.register('xml', xml)
  lowlight.register('json', json)
  lowlight.register('bash', bash)
  lowlight.register('sql', sql)
  
  editor.value = new Editor({
    extensions: [
      StarterKit.configure({ 
        // 禁用 StarterKit 中的这些扩展，因为我们要单独配置
        heading: false,  // 使用自定义 Heading
        codeBlock: false  // 使用 CodeBlockLowlight
      }),
      Underline,
      TextAlign.configure({ types: ['heading', 'paragraph'] }),
      Link.configure({ openOnClick: false }),
      Image.configure({ inline: true }),
      Table.configure({ resizable: true }),
      TableRow,
      TableHeader,
      TableCell,
      Heading.configure({ levels: [1, 2, 3, 4, 5, 6] }),
      CodeBlockLowlight.configure({ lowlight, defaultLanguage: 'javascript' })
    ],
    content: props.content || '<p></p>',
    onCreate: () => { loading.value = false },
    onUpdate: ({ editor }) => {
      emit('update:content', editor.getHTML())
    },
    onSelectionUpdate: ({ editor }) => {
      emit('update:content', editor.getHTML())
    },
    onBlur: ({ editor }) => {
      emit('update:content', editor.getHTML())
    }
  })
})

watch(() => props.content, (val) => {
  const html = editor.value?.getHTML() || ''
  if (editor.value && val !== html) {
    editor.value.commands.setContent(val || '<p></p>', { emitUpdate: false })
  }
})

const setHeading = (event: Event) => {
  const level = (event.target as HTMLSelectElement).value
  if (!level) {
    editor.value?.chain().focus().setParagraph().run()
  } else {
    editor.value?.chain().focus().setHeading({ level: parseInt(level) as 1 | 2 | 3 | 4 | 5 | 6 }).run()
  }
}

const insertLink = () => {
  const url = prompt('请输入链接地址:', 'https://')
  if (url) {
    editor.value?.chain().focus().setLink({ href: url }).run()
  }
}

const insertImage = () => {
  const url = prompt('请输入图片地址:', 'https://')
  if (url) {
    editor.value?.chain().focus().setImage({ src: url }).run()
  }
}

const insertTable = () => {
  const rows = parseInt(prompt('表格行数', '3') || '3')
  const cols = parseInt(prompt('表格列数', '3') || '3')
  editor.value?.chain().focus().insertTable({ rows, cols, withHeaderRow: true }).run()
}

onUnmounted(() => {
  editor.value?.destroy()
})
</script>

<style scoped>
.rich-text-editor {
  background: white;
}

.toolbar-container {
  position: sticky;
  top: 0;
  z-index: 10;
}

.divider-horizontal {
  width: 1px;
  height: 1.5rem;
  background-color: hsl(var(--bc) / 0.2);
}

:deep(.ProseMirror) {
  outline: none;
  min-height: 300px;
}

:deep(.ProseMirror:focus) {
  outline: none;
}

:deep(.ProseMirror p) {
  margin: 0.5rem 0;
}

:deep(.ProseMirror h1),
:deep(.ProseMirror h2),
:deep(.ProseMirror h3),
:deep(.ProseMirror h4),
:deep(.ProseMirror h5),
:deep(.ProseMirror h6) {
  margin: 1rem 0 0.5rem;
  font-weight: bold;
}

:deep(.ProseMirror ul),
:deep(.ProseMirror ol) {
  padding-left: 1.5rem;
  margin: 0.5rem 0;
}

:deep(.ProseMirror table) {
  border-collapse: collapse;
  width: 100%;
  margin: 1rem 0;
}

:deep(.ProseMirror table td),
:deep(.ProseMirror table th) {
  border: 1px solid #ddd;
  padding: 0.5rem;
}

:deep(.ProseMirror table th) {
  background-color: #f5f5f5;
  font-weight: bold;
}

:deep(.ProseMirror pre) {
  background: #f5f5f5;
  border-radius: 0.5rem;
  padding: 1rem;
  overflow-x: auto;
}

:deep(.ProseMirror code) {
  background: #f5f5f5;
  padding: 0.2rem 0.4rem;
  border-radius: 0.25rem;
  font-family: monospace;
}
</style>
