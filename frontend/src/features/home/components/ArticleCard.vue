<template>
  <article class="card bg-base-100 shadow-sm hover:shadow-lg transition-all duration-300 border border-base-300 h-full flex flex-col overflow-hidden group cursor-pointer"
    @click="$router.push(`/articles/${article.uuid}`)">
    <!-- 封面图片 -->
    <div class="w-full h-36 overflow-hidden bg-gradient-to-br from-base-200 to-base-300 relative">
      <img 
        v-if="article.coverImage" 
        :src="article.coverImage" 
        :alt="article.title"
        class="w-full h-full object-cover group-hover:scale-105 transition-transform duration-300"
      />
      <div v-else class="w-full h-full flex items-center justify-center">
        <div class="text-center text-base-content/30">
          <font-awesome-icon icon="image" class="text-3xl mb-1" />
          <p class="text-xs">暂无封面</p>
        </div>
      </div>
      <!-- 阅读量标签 -->
      <div class="absolute bottom-2 left-2 flex items-center gap-1 bg-black/60 backdrop-blur-sm text-white px-2 py-1 rounded text-xs">
        <font-awesome-icon icon="eye" class="text-[10px]" />
        <span>{{ article.viewCount || 0 }}</span>
      </div>
    </div>

    <div class="card-body p-3">
      <!-- 标题 -->
      <h3 class="card-title text-sm line-clamp-2 mb-1 group-hover:text-primary transition-colors leading-tight">
        {{ article.title }}
      </h3>
      
      <!-- 作者、时间和分类 -->
      <div class="flex items-center justify-between text-xs text-base-content/60">
        <div class="flex items-center gap-1.5">
          <span 
            v-if="article.authorName" 
            class="truncate max-w-[70px] hover:text-primary cursor-pointer"
            @click.stop="goToAuthor"
          >
            {{ article.authorName }}
          </span>
          <span class="text-[11px]">
            {{ formatDate(article.publishTime || article.createTime) }}
          </span>
        </div>
        <span v-if="article.category" class="badge badge-xs badge-ghost truncate max-w-[50px]">
          {{ article.category }}
        </span>
      </div>
    </div>
  </article>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'
import type { ArticlePreview } from '@/features/post/types/article.type'

const props = defineProps<{
  article: ArticlePreview
}>()

const router = useRouter()

const goToAuthor = () => {
  if (props.article.authorUuid) {
    router.push(`/user/${props.article.authorUuid}`)
  }
}

const formatDate = (dateString: string): string => {
  const date = new Date(dateString)
  return date.toLocaleDateString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit'
  })
}
</script>

<style scoped>
.line-clamp-2 {
  display: -webkit-box;
  -webkit-line-clamp: 2;
  line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.line-clamp-3 {
  display: -webkit-box;
  -webkit-line-clamp: 3;
  line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
</style>
