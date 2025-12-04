/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** API基础URL */
  readonly VITE_API_BASE_URL: string
  /** 后端API代理目标 */
  readonly VITE_API_PROXY_TARGET: string
  /** 前端开发服务器端口 */
  readonly VITE_PORT: string
  /** 应用标题 */
  readonly VITE_APP_TITLE: string
  /** 应用描述 */
  readonly VITE_APP_DESCRIPTION: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
