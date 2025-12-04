<template>
  <div class="relative h-full">
    <div v-if="loading" class="absolute inset-0 bg-white/70 backdrop-blur-sm flex items-center justify-center z-10">
      <div class="animate-spin rounded-full h-10 w-10 border-2 border-blue-600 border-t-transparent"></div>
      <span class="ml-3 text-gray-600">编辑器加载中...</span>
    </div>
    <div ref="editorEl" class="h-full"></div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted, watch } from 'vue'
import Vditor from 'vditor'
import 'vditor/dist/index.css'

const props = defineProps<{ content: string }>()
const emit = defineEmits<{ (e: 'update:content', v: string): void }>()

const editorEl = ref<HTMLElement>()
const instance = ref<Vditor | null>(null)
const loading = ref(true)

onMounted(() => {
  if (editorEl.value) {
    instance.value = new Vditor(editorEl.value, {
      height: '100%',
      placeholder: '开始编写你的文章...',
      cdn: '/vditor',
      cache: { enable: true, id: 'write-vditor-cache' },
      toolbar: [
        { name: 'emoji', tip: '表情', tipPosition: 's' },
        { name: 'headings', tip: '标题', tipPosition: 's' },
        { name: 'bold', tip: '加粗', tipPosition: 's' },
        { name: 'italic', tip: '斜体', tipPosition: 's' },
        { name: 'strike', tip: '删除线', tipPosition: 's' },
        { name: 'link', tip: '链接', tipPosition: 's' },
        { name: 'list', tip: '无序列表', tipPosition: 's' },
        { name: 'ordered-list', tip: '有序列表', tipPosition: 's' },
        { name: 'check', tip: '任务列表', tipPosition: 's' },
        { name: 'outdent', tip: '减少缩进', tipPosition: 's' },
        { name: 'indent', tip: '增加缩进', tipPosition: 's' },
        { name: 'quote', tip: '引用', tipPosition: 's' },
        { name: 'line', tip: '分割线', tipPosition: 's' },
        { name: 'code', tip: '代码块', tipPosition: 's' },
        { name: 'inline-code', tip: '行内代码', tipPosition: 's' },
        { name: 'insert-before', tip: '前插入', tipPosition: 's' },
        { name: 'insert-after', tip: '后插入', tipPosition: 's' },
        '|',  // 分隔符
        { name: 'undo', tip: '撤销 (Ctrl+Z)', tipPosition: 's' },
        { name: 'redo', tip: '重做 (Ctrl+Y)', tipPosition: 's' },
        '|',  // 分隔符
        { name: 'upload', tip: '上传图片', tipPosition: 's' },
        { name: 'edit-mode', tip: '编辑模式', tipPosition: 's' }
      ],
      mode: 'ir',
      counter: { enable: true, type: 'text' },
      tab: '\t',
      typewriterMode: true,
      input: (value: string) => {
        emit('update:content', value)
      },
      blur: (value: string) => {
        emit('update:content', value)
      },
      after: () => {
        loading.value = false
        if (props.content) instance.value?.setValue(props.content)
      }
    })
  }
})

watch(() => props.content, (val) => {
  // 确保 Vditor 实例已完全初始化且不在 loading 状态
  if (instance.value && !loading.value) {
    try {
      const currentValue = instance.value.getValue()
      if (val !== currentValue) {
        instance.value.setValue(val || '')
      }
    } catch (error) {
      // Vditor 还未完全初始化，忽略此次更新
      console.debug('Vditor 未完全初始化:', error)
    }
  }
})

onUnmounted(() => instance.value?.destroy())
</script>
