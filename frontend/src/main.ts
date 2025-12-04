import './assets/main.css'

import { createApp } from 'vue'
import { createPinia } from 'pinia'
import piniaPluginPersistedstate from 'pinia-plugin-persistedstate'
import { library } from '@fortawesome/fontawesome-svg-core'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import {
  faChevronDown,
  faClock,
  faArrowLeft,
  faFileLines,
  faTags,
  faBold,
  faItalic,
  faUnderline,
  faStrikethrough,
  faQuoteRight,
  faLink,
  faImage,
  faListUl,
  faListOl,
  faTable,
  faPlus,
  faMinus,
  faHeading,
  faTrash,
  faCode,
  faUndo,
  faPenToSquare,
  faFont,
  faAlignLeft,
  faAlignCenter,
  faAlignRight,
  faAlignJustify,
  faRedo,
  faSave,
  faTimes,
  faPaperPlane,
  faRightFromBracket,
  faBars,
  faArrowRight,
  faCalendarDays,
  faTag,
  faChevronUp,
  faEye,
  faCheckCircle,
  faTimesCircle,
  faQuoteLeft,
  faFileCode,
  faUser,
  faTriangleExclamation,
} from '@fortawesome/free-solid-svg-icons'

import App from './App.vue'
import router from './router'

// 创建pinia实例并添加持久化插件
const pinia = createPinia()
pinia.use(piniaPluginPersistedstate)

const app = createApp(App)

app.use(pinia)
app.use(router)

library.add(
  faChevronDown,
  faClock,
  faArrowLeft,
  faFileLines,
  faTags,
  faBold,
  faItalic,
  faUnderline,
  faStrikethrough,
  faQuoteRight,
  faLink,
  faImage,
  faListUl,
  faListOl,
  faPlus,
  faMinus,
  faHeading,
  faTrash,
  faCode,
  faUndo,
  faPenToSquare,
  faFont,
  faAlignLeft,
  faAlignCenter,
  faAlignRight,
  faAlignJustify,
  faTable,
  faRedo,
  faSave,
  faTimes,
  faPaperPlane,
  faRightFromBracket,
  faBars,
  faArrowRight,
  faCalendarDays,
  faTag,
  faChevronUp,
  faEye,
  faCheckCircle,
  faTimesCircle,
  faQuoteLeft,
  faFileCode,
  faUser,
  faTriangleExclamation
)
app.component('font-awesome-icon', FontAwesomeIcon)

// 初始化认证状态
import { useAuthStore } from '@/features/auth/stores/auth.store'
const authStore = useAuthStore()
authStore.initAuth()

app.mount('#app')
