import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import vueDevTools from 'vite-plugin-vue-devtools'
import path from 'node:path'

// https://vitejs.dev/config/
export default defineConfig(({ mode }) => {
  // 加载环境变量（从 ../deploy/.env）
  const env = loadEnv(mode, path.resolve(__dirname, '../deploy'), '')
  
  return {
    plugins: [
      vue(),
      vueDevTools(),
    ],
    resolve: {
      alias: {
        '@': path.resolve(__dirname, './src'),
        '@features': path.resolve(__dirname, './src/features'),
      }
    },
    server: {
      host: 'localhost',
      port: parseInt(env.VITE_PORT || '3000'),
      proxy: {
        '/api': {
          target: env.VITE_API_PROXY_TARGET || 'http://localhost:5000',
          changeOrigin: true,
        }
      }
    },
    // 确保环境变量以 VITE_ 开头的可以在客户端使用
    envDir: path.resolve(__dirname, '../deploy'),
  }
})