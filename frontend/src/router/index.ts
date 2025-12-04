import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '@/features/home/views/HomeView.vue'
import { useAuthStore } from '@/features/auth/stores/auth.store'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
    },
    {
      path: '/login',
      name: 'login',
      component: () => import('@/features/auth/views/LoginView.vue'),
    },
    {
      path: '/register',
      name: 'register',
      component: () => import('@/features/auth/views/RegisterView.vue'),
    },
    {
      path: '/write',
      name: 'write',
      component: () => import('@/features/post/pages/WriteContainerPage.vue'),
    },
    {
      path: '/write/submit',
      name: 'write-submit',
      component: () => import('@/features/post/pages/SubmitArticlePage.vue'),
      meta: { requiresAuth: true },
    },
    {
      path: '/articles/:id',
      name: 'article',
      component: () => import('@/features/post/views/ArticleDetailView.vue'),
    },
    {
      path: '/admin-preview/:id',
      name: 'admin-preview',
      component: () => import('@/features/admin/views/AdminArticlePreview.vue'),
      meta: { requiresAdmin: true },
    },
    {
      path: '/categories/:uuid',
      name: 'category',
      component: () => import('@/features/post/views/CategoryView.vue'),
    },
    {
      path: '/admin',
      name: 'admin',
      redirect: '/admin/review',
      meta: { requiresAdmin: true },
    },
    {
      path: '/admin/login',
      name: 'admin-login',
      component: () => import('@/features/admin/views/AdminLoginView.vue'),
    },
    {
      path: '/admin/access-denied',
      name: 'admin-access-denied',
      component: () => import('@/features/admin/views/AccessDeniedView.vue'),
    },
    {
      path: '/admin/cannot-post',
      name: 'admin-cannot-post',
      component: () => import('@/features/admin/views/AdminCannotPostView.vue'),
    },
    {
      path: '/admin/review',
      name: 'admin-review',
      component: () => import('@/features/admin/views/AdminReviewView.vue'),
      meta: { requiresAdmin: true },
    },
    {
      path: '/admin/articles',
      name: 'admin-articles',
      component: () => import('@/features/admin/views/AdminArticleList.vue'),
      meta: { requiresAdmin: true },
    },
    {
      path: '/admin/categories',
      name: 'admin-categories',
      component: () => import('@/features/admin/views/AdminCategoriesView.vue'),
      meta: { requiresAdmin: true },
    },
  ],
})

// 路由守卫：检查需要认证的路由
router.beforeEach((to, from, next) => {
  const requiresAuth = to.matched.some(record => record.meta.requiresAuth)
  const requiresAdmin = to.matched.some(record => record.meta.requiresAdmin)
  const token = localStorage.getItem('token')
  
  // 复用 authStore 的 isAdmin 逻辑
  const authStore = useAuthStore()
  const isAdmin = authStore.isAdmin
  const isUser = token && !isAdmin

  // 调试信息
  console.log('[Router Guard]', {
    to: to.path,
    token: !!token,
    isAdmin,
    isUser,
    requiresAuth,
    requiresAdmin
  })

  // 检查管理员路由
  if (requiresAdmin) {
    // 如果是普通用户登录状态，显示访问拒绝页面
    if (isUser && to.name !== 'admin-access-denied') {
      next({ name: 'admin-access-denied' })
      return
    }
    // 如果没有token或不是管理员，重定向到管理员登录页
    if (!isAdmin && to.name !== 'admin-login' && to.name !== 'admin-access-denied') {
      next({ path: '/admin/login', query: { redirect: to.fullPath } })
      return
    }
    // 管理员路由验证通过，直接放行
    next()
    return
  }

  // 检查普通用户认证
  if (requiresAuth && !isUser) {
    // 如果是管理员访问用户页面，显示专门的提示页面
    if (isAdmin) {
      next({ name: 'admin-cannot-post' })
      return
    }
    // 未登录用户，重定向到登录页
    next({
      path: '/login',
      query: { redirect: to.fullPath }
    })
  } else {
    next()
  }
})

export default router
