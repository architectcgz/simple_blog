/** @type {import('tailwindcss').Config} */
export default {
    content: [
        "./index.html",
        "./src/**/*.{vue,js,ts,jsx,tsx}",
    ],
    darkMode: 'class', // 启用 class 模式的暗色主题
    theme: {
        screens: {
            'sm': '640px',
            'md': '768px', 
            'lg': '1024px',
            'xl': '1280px',
        },
        extend: {
            colors: {
                // 自定义颜色变量，支持暗色主题
                'bg-primary': 'var(--bg-primary)',
                'bg-secondary': 'var(--bg-secondary)',
                'text-primary': 'var(--text-primary)',
                'text-secondary': 'var(--text-secondary)',
            }
        },
    },
    plugins: [
        require("daisyui"),
        require("@tailwindcss/typography"),
    ],
    daisyui: {
        themes: [
            {
                light: {
                    "primary": "#ec4899",     // 柔美粉色
                    "secondary": "#f472b6",   // 明亮粉色
                    "accent": "#fbbf24",      // 温暖金色
                    "neutral": "#6b7280",     // 柔和灰色
                    "base-100": "#ffffff",    // 纯白色
                    "base-200": "#fdf2f8",    // 极淡粉色
                    "base-300": "#fce7f3",    // 淡粉色
                    "base-content": "#374151", // 深灰色文字
                    "info": "#3b82f6",
                    "success": "#10b981",
                    "warning": "#f59e0b",
                    "error": "#ef4444",
                },
                dark: {
                    "primary": "#f472b6",     // 亮粉色
                    "secondary": "#ec4899",   // 深粉色
                    "accent": "#fde047",      // 亮黄色
                    "neutral": "#9ca3af",     // 中性灰色
                    "base-100": "#1f2937",    // 深灰背景
                    "base-200": "#374151",    // 中灰背景
                    "base-300": "#4b5563",    // 浅灰背景
                    "base-content": "#f9fafb", // 浅色文字
                    "info": "#60a5fa",
                    "success": "#34d399",
                    "warning": "#fbbf24",
                    "error": "#f87171",
                }
            }
        ],
        darkTheme: "dark",
    },
    mode:"jit"
}
