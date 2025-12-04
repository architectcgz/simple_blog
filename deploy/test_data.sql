-- ========================================
-- Simple Blog 测试数据
-- 注意：此文件仅包含测试数据，不包含表结构
-- 表结构由 EF Core 自动创建
-- 此脚本在数据库初始化时自动执行
-- ========================================

-- 清空现有测试数据（如果存在）
DELETE FROM "article_views";
DELETE FROM "articles";
DELETE FROM "categorys";
DELETE FROM "users";
DELETE FROM "admins";
DELETE FROM "refresh_tokens";

-- ========================================
-- 插入分类数据
-- ========================================
INSERT INTO "categorys" ("id", "name", "description", "parent_id", "is_active", "created_at", "uuid", "is_deleted") VALUES 
(1, '技术', '技术相关文章', NULL, true, CURRENT_TIMESTAMP, gen_random_uuid()::varchar, false),
(2, '生活', '生活随笔', NULL, true, CURRENT_TIMESTAMP, gen_random_uuid()::varchar, false),
(3, '编程', '编程技术分享', 1, true, CURRENT_TIMESTAMP, gen_random_uuid()::varchar, false),
(4, '前端', '前端开发', 3, true, CURRENT_TIMESTAMP, gen_random_uuid()::varchar, false),
(5, '后端', '后端开发', 3, true, CURRENT_TIMESTAMP, gen_random_uuid()::varchar, false);

-- ========================================
-- 插入用户数据（密码都是：Aa123456）
-- ========================================
INSERT INTO "users" ("id", "username", "email", "password_hash", "nick_name", "bio", "avatar_url", "created_at", "updated_at", "is_active", "is_deleted", "uuid") VALUES 
(1, 'testuser', 'test@example.com', '$2a$11$2emXpmq4kGQCiN9BtJYpX.VdChxPhC0q91WWm.8p3vQ1mN4j/Q/Va', '测试用户', '这是一个测试用户', NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, true, false, gen_random_uuid()::varchar),
(2, 'author', 'author@example.com', '$2a$11$2emXpmq4kGQCiN9BtJYpX.VdChxPhC0q91WWm.8p3vQ1mN4j/Q/Va', '文章作者', '热爱写作的作者', NULL, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, true, false, gen_random_uuid()::varchar);

-- ========================================
-- 插入管理员数据 管理员密码是Aa123456
-- ========================================
INSERT INTO "admins" ("id", "username", "password_hash", "email", "created_at", "updated_at", "uuid") VALUES 
(1, '超级管理员', '$2a$11$FCNmmkBKhsDhpOwpJ5sez.0P0nu4ElwWXYJ6D.ReJh4.VHUofxmo.', 'admin@example.com', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, gen_random_uuid()::varchar);

-- ========================================
-- 插入测试文章数据（10条）
-- ========================================
INSERT INTO "articles" ("id", "title", "content", "content_type", "status", "created_at", "updated_at", "published_at", "summary", "view_count", "uuid", "user_uuid", "category_uuid", "is_deleted") VALUES 
(1, 'Vue 3 组合式 API 完全指南', 
'# Vue 3 组合式 API 完全指南

## 什么是组合式 API？

组合式 API（Composition API）是 Vue 3 中引入的一套新的 API，它提供了一种更灵活的方式来组织组件逻辑。

## 核心概念

### 1. setup 函数
setup 函数是组合式 API 的入口点，它在组件创建之前执行。

```javascript
export default {
  setup() {
    // 组件逻辑
    return {
      // 暴露给模板的数据和方法
    }
  }
}
```

### 2. 响应式 API
- `ref()`: 创建响应式引用
- `reactive()`: 创建响应式对象
- `computed()`: 创建计算属性

## 优势
1. 更好的代码组织
2. 更好的类型推导
3. 更灵活的逻辑复用

## 总结
组合式 API 是 Vue 3 的核心特性，掌握它能让你的代码更加优雅和可维护。', 
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '10 days', CURRENT_TIMESTAMP - INTERVAL '10 days', CURRENT_TIMESTAMP - INTERVAL '10 days', 'Vue 3 组合式 API 详解', 156, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 4), false),

(2, '.NET 9 新特性解析', 
'# .NET 9 新特性解析

.NET 9 是微软最新发布的 .NET 版本，带来了许多令人兴奋的新特性。

## 性能改进

### 1. JIT 编译器优化
- 更快的启动时间
- 更低的内存占用
- 更好的代码生成

### 2. GC 改进
垃圾回收器进行了重大改进，特别是在大堆场景下的性能。

## 新的 API

### TimeProvider
新增的 TimeProvider 抽象使时间处理更加可测试。

```csharp
public class MyService
{
    private readonly TimeProvider _timeProvider;
    
    public MyService(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }
}
```

## ASP.NET Core 改进
- 更好的 OpenAPI 支持
- 改进的最小 API
- 新的身份验证功能

## 总结
.NET 9 是一个重要的版本，值得升级！', 
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '9 days', CURRENT_TIMESTAMP - INTERVAL '9 days', CURRENT_TIMESTAMP - INTERVAL '9 days', '.NET 9 带来的新特性', 234, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 5), false),

(3, 'PostgreSQL 性能优化实践', 
'# PostgreSQL 性能优化实践

PostgreSQL 是一个功能强大的开源关系型数据库，但要发挥其最佳性能需要一些优化技巧。

## 索引优化

### 1. B-Tree 索引
最常用的索引类型，适合大多数查询场景。

```sql
CREATE INDEX idx_articles_created_at ON articles(created_at);
```

### 2. 部分索引
只为满足特定条件的行创建索引。

```sql
CREATE INDEX idx_active_articles ON articles(id) WHERE is_deleted = false;
```

## 查询优化

### EXPLAIN ANALYZE
使用 EXPLAIN ANALYZE 分析查询执行计划。

```sql
EXPLAIN ANALYZE SELECT * FROM articles WHERE status = ''Approved'';
```

## 配置优化
- shared_buffers: 设置为系统内存的 25%
- work_mem: 根据并发查询数调整
- maintenance_work_mem: 用于维护操作

## 总结
合理的索引和配置能显著提升 PostgreSQL 性能。', 
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '8 days', CURRENT_TIMESTAMP - INTERVAL '8 days', CURRENT_TIMESTAMP - INTERVAL '8 days', 'PostgreSQL 性能优化技巧', 189, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 5), false),

(4, 'Docker 容器化部署最佳实践', 
'# Docker 容器化部署最佳实践

Docker 已经成为现代应用部署的标准方式。本文分享一些 Docker 使用的最佳实践。

## Dockerfile 优化

### 1. 使用多阶段构建
减小最终镜像大小。

```dockerfile
FROM node:20-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build

FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
```

### 2. 合理使用缓存层
将不常变化的指令放在前面。

## Docker Compose

### 服务编排
使用 docker-compose.yml 管理多容器应用。

```yaml
version: ''3.8''
services:
  app:
    build: .
    ports:
      - "3000:3000"
  db:
    image: postgres:15
```

## 安全建议
1. 不要以 root 用户运行
2. 使用官方基础镜像
3. 定期更新镜像

## 总结
遵循最佳实践能让你的 Docker 应用更安全、更高效。', 
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '7 days', CURRENT_TIMESTAMP - INTERVAL '7 days', CURRENT_TIMESTAMP - INTERVAL '7 days', 'Docker 部署实践指南', 312, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 1), false),

(5, 'TypeScript 高级类型技巧', 
'# TypeScript 高级类型技巧

TypeScript 的类型系统非常强大，掌握高级类型能让你的代码更加类型安全。

## 工具类型

### 1. Partial<T>
将所有属性变为可选。

```typescript
interface User {
  id: number;
  name: string;
  email: string;
}

type PartialUser = Partial<User>;
// { id?: number; name?: string; email?: string; }
```

### 2. Pick<T, K>
从类型中选择特定属性。

```typescript
type UserPreview = Pick<User, ''id'' | ''name''>;
```

## 条件类型

```typescript
type IsString<T> = T extends string ? true : false;
```

## 映射类型

```typescript
type Readonly<T> = {
  readonly [P in keyof T]: T[P];
};
```

## 实用技巧
1. 使用 const 断言
2. 善用类型守卫
3. 利用模板字面量类型

## 总结
TypeScript 的类型系统值得深入学习！', 
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '6 days', CURRENT_TIMESTAMP - INTERVAL '6 days', CURRENT_TIMESTAMP - INTERVAL '6 days', 'TypeScript 高级类型使用', 278, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 4), false),

(6, 'Redis 缓存策略详解', 
'# Redis 缓存策略详解

Redis 是最流行的内存数据库，合理使用缓存策略能显著提升应用性能。

## 缓存模式

### 1. Cache-Aside（旁路缓存）
应用程序直接与缓存和数据库交互。

```csharp
public async Task<User> GetUserAsync(int id)
{
    var cached = await _redis.GetAsync($"user:{id}");
    if (cached != null) return cached;
    
    var user = await _db.Users.FindAsync(id);
    await _redis.SetAsync($"user:{id}", user, TimeSpan.FromMinutes(10));
    return user;
}
```

### 2. Write-Through（写穿）
写入时同时更新缓存和数据库。

## 过期策略

### 滑动过期
每次访问时重置过期时间。

```csharp
await _redis.SetAsync(key, value, new DistributedCacheEntryOptions
{
    SlidingExpiration = TimeSpan.FromMinutes(10)
});
```

### 绝对过期
固定的过期时间。

## 缓存雪崩预防
1. 设置随机过期时间
2. 使用互斥锁
3. 永不过期 + 异步更新

## 总结
选择合适的缓存策略对系统性能至关重要。', 
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '5 days', CURRENT_TIMESTAMP - INTERVAL '5 days', CURRENT_TIMESTAMP - INTERVAL '5 days', 'Redis 缓存使用策略', 421, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 5), false),

(7, '前端性能优化清单', 
'# 前端性能优化清单

前端性能直接影响用户体验，这里是一份完整的优化清单。

## 加载性能

### 1. 代码分割
使用动态导入实现按需加载。

```javascript
const UserProfile = () => import(''./UserProfile.vue'');
```

### 2. 图片优化
- 使用 WebP 格式
- 实现懒加载
- 使用响应式图片

```html
<img 
  src="image.webp" 
  loading="lazy"
  srcset="small.webp 480w, large.webp 1080w"
/>
```

## 运行时性能

### 虚拟滚动
处理大列表时使用虚拟滚动。

### 防抖和节流
优化高频事件处理。

```javascript
const debouncedSearch = debounce((query) => {
  search(query);
}, 300);
```

## 构建优化
1. Tree Shaking
2. 压缩代码
3. 使用 CDN

## 监控
使用 Lighthouse 和 Web Vitals 监控性能指标。

## 总结
性能优化是一个持续的过程，需要不断测量和改进。', 
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '4 days', CURRENT_TIMESTAMP - INTERVAL '4 days', CURRENT_TIMESTAMP - INTERVAL '4 days', '前端性能优化技巧', 367, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 4), false),

(8, 'Git 工作流最佳实践', 
'# Git 工作流最佳实践

良好的 Git 工作流能提高团队协作效率。

## Git Flow

### 分支策略
- master: 生产环境
- develop: 开发环境
- feature/*: 功能分支
- hotfix/*: 紧急修复

```bash
# 创建功能分支
git checkout -b feature/user-auth develop

# 完成后合并
git checkout develop
git merge --no-ff feature/user-auth
```

## Commit 规范

### Conventional Commits
使用标准化的提交信息格式。

```
feat: 添加用户登录功能
fix: 修复密码验证bug
docs: 更新 API 文档
style: 格式化代码
refactor: 重构用户服务
test: 添加单元测试
chore: 更新依赖包
```

## 常用命令

### 交互式变基
```bash
git rebase -i HEAD~3
```

### 暂存工作
```bash
git stash save "work in progress"
git stash pop
```

## 总结
规范的 Git 工作流让代码管理更加有序。', 
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '3 days', CURRENT_TIMESTAMP - INTERVAL '3 days', CURRENT_TIMESTAMP - INTERVAL '3 days', 'Git 工作流程规范', 295, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 1), false),

(9, '微服务架构设计原则', 
'# 微服务架构设计原则

微服务架构是现代应用的主流架构模式。

## 核心原则

### 1. 单一职责
每个服务只负责一个业务领域。

### 2. 独立部署
服务可以独立部署和扩展。

### 3. 去中心化
避免单点故障，提高系统可用性。

## 服务拆分

### 按业务能力拆分
- 用户服务
- 订单服务
- 支付服务
- 通知服务

### 按子域拆分
使用领域驱动设计（DDD）指导拆分。

## 服务通信

### 同步通信
使用 REST API 或 gRPC。

```csharp
public class OrderService
{
    private readonly HttpClient _httpClient;
    
    public async Task<User> GetUserAsync(int userId)
    {
        return await _httpClient.GetFromJsonAsync<User>(
            $"http://user-service/api/users/{userId}");
    }
}
```

### 异步通信
使用消息队列（RabbitMQ、Kafka）。

## 服务治理
1. 服务发现
2. 负载均衡
3. 熔断降级
4. 分布式追踪

## 总结
微服务架构需要权衡复杂度和收益。', 
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '2 days', CURRENT_TIMESTAMP - INTERVAL '2 days', CURRENT_TIMESTAMP - INTERVAL '2 days', '微服务架构设计指南', 456, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 1), false),

(10, '我的编程学习之路', 
'# 我的编程学习之路

分享一下我从零基础到成为开发者的学习经历。

## 起步阶段

### 选择方向
最开始我选择了 Web 开发，因为能快速看到成果，很有成就感。

### 学习资源
- 在线课程：慕课网、B站
- 书籍：《JavaScript 高级程序设计》
- 实践：做一些小项目

## 进阶阶段

### 深入学习
- 学习框架：Vue、React
- 后端开发：Node.js、.NET
- 数据库：MySQL、PostgreSQL

### 参与开源
给开源项目提交 PR 是很好的学习方式。

## 持续成长

### 技术博客
写博客能加深理解，也能帮助他人。

### 技术社区
- GitHub
- Stack Overflow
- 掘金、思否

## 建议

1. **打好基础**：不要急于学习框架
2. **多动手**：理论要结合实践
3. **持续学习**：技术更新很快
4. **保持热情**：编程是一场马拉松

## 总结
学习编程没有捷径，但坚持就会有收获。希望我的经历能给你一些启发！', 
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '1 day', CURRENT_TIMESTAMP - INTERVAL '1 day', CURRENT_TIMESTAMP - INTERVAL '1 day', '编程学习经验分享', 523, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 2), false),

(11, 'RESTful API 设计规范',
'# RESTful API 设计规范

设计良好的 API 是后端开发的核心技能。本文介绍 RESTful API 的设计规范和最佳实践。

## 基本原则

### 1. 使用名词而非动词
资源应该用名词表示，操作通过 HTTP 方法体现。

```
✅ GET /api/users
❌ GET /api/getUsers

✅ POST /api/articles
❌ POST /api/createArticle
```

### 2. 使用复数形式
资源名称统一使用复数。

```
✅ /api/users
❌ /api/user
```

## HTTP 方法

### GET - 获取资源
```
GET /api/users          # 获取用户列表
GET /api/users/123      # 获取单个用户
```

### POST - 创建资源
```
POST /api/users
Content-Type: application/json

{
  "username": "john",
  "email": "john@example.com"
}
```

### PUT - 完整更新
```
PUT /api/users/123
Content-Type: application/json

{
  "username": "john_updated",
  "email": "john@example.com"
}
```

### PATCH - 部分更新
```
PATCH /api/users/123
Content-Type: application/json

{
  "email": "newemail@example.com"
}
```

### DELETE - 删除资源
```
DELETE /api/users/123
```

## 状态码规范

### 2xx 成功
- 200 OK - 请求成功
- 201 Created - 创建成功
- 204 No Content - 删除成功

### 4xx 客户端错误
- 400 Bad Request - 请求参数错误
- 401 Unauthorized - 未认证
- 403 Forbidden - 无权限
- 404 Not Found - 资源不存在

### 5xx 服务器错误
- 500 Internal Server Error - 服务器错误

## 分页和过滤

### 分页参数
```
GET /api/articles?page=1&pageSize=20
```

### 排序
```
GET /api/articles?sortBy=createdAt&order=desc
```

### 过滤
```
GET /api/articles?status=published&category=tech
```

## 版本控制

### URL 版本
```
GET /api/v1/users
GET /api/v2/users
```

### Header 版本
```
GET /api/users
Accept: application/vnd.api.v1+json
```

## 总结
遵循 RESTful 规范能让 API 更加直观和易用。',
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '12 hours', CURRENT_TIMESTAMP - INTERVAL '12 hours', CURRENT_TIMESTAMP - INTERVAL '12 hours', 'RESTful API 设计最佳实践', 198, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 5), false),

(12, 'CSS Grid 布局完全指南',
'# CSS Grid 布局完全指南

CSS Grid 是最强大的 CSS 布局系统，让复杂布局变得简单。

## 基础概念

### Grid 容器
```css
.container {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  grid-gap: 20px;
}
```

### Grid 项目
```css
.item {
  grid-column: 1 / 3;
  grid-row: 1 / 2;
}
```

## 常用属性

### 定义列和行
```css
.container {
  /* 固定宽度 */
  grid-template-columns: 200px 200px 200px;
  
  /* 百分比 */
  grid-template-columns: 33.33% 33.33% 33.33%;
  
  /* fr 单位 */
  grid-template-columns: 1fr 2fr 1fr;
  
  /* repeat 函数 */
  grid-template-columns: repeat(3, 1fr);
  
  /* auto-fill */
  grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
}
```

### 间距
```css
.container {
  gap: 20px;
  /* 或者 */
  row-gap: 20px;
  column-gap: 10px;
}
```

### 对齐
```css
.container {
  justify-items: center;    /* 水平对齐 */
  align-items: center;      /* 垂直对齐 */
  justify-content: center;  /* 整体水平对齐 */
  align-content: center;    /* 整体垂直对齐 */
}
```

## 实用布局

### 响应式网格
```css
.grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 1rem;
}
```

### 圣杯布局
```css
.layout {
  display: grid;
  grid-template-areas:
    "header header header"
    "sidebar main aside"
    "footer footer footer";
  grid-template-columns: 200px 1fr 200px;
  grid-template-rows: auto 1fr auto;
  min-height: 100vh;
}

.header { grid-area: header; }
.sidebar { grid-area: sidebar; }
.main { grid-area: main; }
.aside { grid-area: aside; }
.footer { grid-area: footer; }
```

## Grid vs Flexbox

### 使用 Grid
- 二维布局
- 复杂的网格系统
- 整体布局

### 使用 Flexbox
- 一维布局
- 组件内部布局
- 简单的对齐

## 总结
CSS Grid 让布局变得简单而强大，是现代前端开发必备技能。',
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '8 hours', CURRENT_TIMESTAMP - INTERVAL '8 hours', CURRENT_TIMESTAMP - INTERVAL '8 hours', 'CSS Grid 布局教程', 267, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 4), false),

(13, 'Linux 常用命令速查',
'# Linux 常用命令速查

Linux 命令行是开发者的必备技能。这里整理了最常用的命令。

## 文件操作

### 查看文件
```bash
ls -la              # 列出所有文件（包括隐藏文件）
cat file.txt        # 查看文件内容
less file.txt       # 分页查看
head -n 10 file.txt # 查看前10行
tail -f app.log     # 实时查看日志
```

### 文件操作
```bash
cp source dest      # 复制文件
mv old new          # 移动/重命名
rm file.txt         # 删除文件
rm -rf directory    # 删除目录
mkdir -p a/b/c      # 创建多级目录
```

### 查找文件
```bash
find . -name "*.js"                    # 按名称查找
find . -type f -mtime -7               # 查找7天内修改的文件
grep -r "TODO" .                       # 递归搜索内容
```

## 进程管理

### 查看进程
```bash
ps aux              # 查看所有进程
ps aux | grep node  # 查找特定进程
top                 # 实时进程监控
htop                # 更友好的进程监控
```

### 管理进程
```bash
kill 1234           # 终止进程
kill -9 1234        # 强制终止
killall node        # 终止所有node进程
```

## 网络命令

### 网络测试
```bash
ping google.com     # 测试连接
curl https://api.example.com  # 发送HTTP请求
wget https://example.com/file.zip  # 下载文件
```

### 端口和连接
```bash
netstat -tulpn      # 查看监听端口
ss -tulpn           # 更快的端口查看
lsof -i :3000       # 查看占用3000端口的进程
```

## 系统信息

### 系统状态
```bash
df -h               # 磁盘使用情况
du -sh *            # 目录大小
free -h             # 内存使用情况
uptime              # 系统运行时间
```

### 用户和权限
```bash
whoami              # 当前用户
sudo su             # 切换到root
chmod 755 file      # 修改权限
chown user:group file  # 修改所有者
```

## 压缩和解压

```bash
tar -czf archive.tar.gz directory/  # 压缩
tar -xzf archive.tar.gz             # 解压
zip -r archive.zip directory/       # zip压缩
unzip archive.zip                   # 解压zip
```

## 文本处理

```bash
grep "error" app.log                # 搜索
sed ''s/old/new/g'' file.txt          # 替换
awk ''{print $1}'' file.txt           # 提取列
sort file.txt                       # 排序
uniq file.txt                       # 去重
wc -l file.txt                      # 统计行数
```

## 总结
熟练掌握这些命令能大大提高工作效率。建议多练习，形成肌肉记忆。',
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '6 hours', CURRENT_TIMESTAMP - INTERVAL '6 hours', CURRENT_TIMESTAMP - INTERVAL '6 hours', 'Linux 命令行使用指南', 342, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 1), false),

(14, 'JavaScript 异步编程演进',
'# JavaScript 异步编程演进

JavaScript 异步编程经历了多个阶段的演进，让我们一起回顾这段历史。

## 回调函数时代

### 回调地狱
```javascript
getData(function(a) {
  getMoreData(a, function(b) {
    getMoreData(b, function(c) {
      getMoreData(c, function(d) {
        console.log(d);
      });
    });
  });
});
```

### 问题
- 代码难以阅读和维护
- 错误处理困难
- 回调地狱（Callback Hell）

## Promise 时代

### 基本用法
```javascript
getData()
  .then(a => getMoreData(a))
  .then(b => getMoreData(b))
  .then(c => getMoreData(c))
  .then(d => console.log(d))
  .catch(error => console.error(error));
```

### Promise 链式调用
```javascript
Promise.resolve(1)
  .then(x => x + 1)
  .then(x => x * 2)
  .then(x => console.log(x)); // 4
```

### Promise.all
```javascript
Promise.all([
  fetch(''/api/users''),
  fetch(''/api/posts''),
  fetch(''/api/comments'')
]).then(([users, posts, comments]) => {
  console.log(users, posts, comments);
});
```

## Async/Await 时代

### 现代写法
```javascript
async function fetchData() {
  try {
    const a = await getData();
    const b = await getMoreData(a);
    const c = await getMoreData(b);
    const d = await getMoreData(c);
    console.log(d);
  } catch (error) {
    console.error(error);
  }
}
```

### 并行执行
```javascript
async function fetchAll() {
  const [users, posts, comments] = await Promise.all([
    fetch(''/api/users''),
    fetch(''/api/posts''),
    fetch(''/api/comments'')
  ]);
  return { users, posts, comments };
}
```

### 错误处理
```javascript
async function safeRequest() {
  try {
    const response = await fetch(''/api/data'');
    const data = await response.json();
    return data;
  } catch (error) {
    console.error(''Request failed:'', error);
    return null;
  }
}
```

## 最佳实践

### 1. 避免阻塞
```javascript
// ❌ 串行执行
const user = await getUser();
const posts = await getPosts();

// ✅ 并行执行
const [user, posts] = await Promise.all([
  getUser(),
  getPosts()
]);
```

### 2. 合理使用 try-catch
```javascript
async function processData() {
  try {
    const data = await fetchData();
    return processResult(data);
  } catch (error) {
    logger.error(error);
    throw new AppError(''Data processing failed'');
  }
}
```

### 3. 避免忘记 await
```javascript
// ❌ 忘记 await
async function bad() {
  const data = fetchData(); // 返回 Promise
  console.log(data); // Promise 对象
}

// ✅ 正确使用
async function good() {
  const data = await fetchData();
  console.log(data); // 实际数据
}
```

## 总结
从回调到 Promise 再到 Async/Await，JavaScript 异步编程变得越来越优雅。掌握这些模式对现代 JavaScript 开发至关重要。',
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '4 hours', CURRENT_TIMESTAMP - INTERVAL '4 hours', CURRENT_TIMESTAMP - INTERVAL '4 hours', 'JavaScript 异步编程历史', 289, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 4), false),

(15, '数据库索引优化实战',
'# 数据库索引优化实战

索引是数据库性能优化的关键。本文通过实际案例讲解索引优化技巧。

## 索引基础

### 什么时候需要索引？
- WHERE 子句中的列
- JOIN 条件列
- ORDER BY 和 GROUP BY 的列
- 频繁查询的列

### 什么时候不需要索引？
- 数据量很小的表
- 频繁更新的列
- 选择性很低的列（如性别）

## 索引类型

### B-Tree 索引（最常用）
```sql
CREATE INDEX idx_users_email ON users(email);
```

### 唯一索引
```sql
CREATE UNIQUE INDEX idx_users_username ON users(username);
```

### 复合索引
```sql
CREATE INDEX idx_articles_status_created 
ON articles(status, created_at);
```

### 部分索引
```sql
CREATE INDEX idx_active_articles 
ON articles(id) 
WHERE is_deleted = false AND status = ''published'';
```

## 优化案例

### 案例1：慢查询优化

**问题查询**：
```sql
SELECT * FROM articles 
WHERE status = ''published'' 
ORDER BY created_at DESC 
LIMIT 10;
```

**执行计划**：
```sql
EXPLAIN ANALYZE 
SELECT * FROM articles 
WHERE status = ''published'' 
ORDER BY created_at DESC 
LIMIT 10;
```

**优化方案**：
```sql
-- 创建复合索引
CREATE INDEX idx_articles_status_created 
ON articles(status, created_at DESC);
```

### 案例2：JOIN 优化

**问题查询**：
```sql
SELECT a.*, u.username 
FROM articles a
JOIN users u ON a.user_id = u.id
WHERE a.status = ''published'';
```

**优化方案**：
```sql
-- 确保 JOIN 列有索引
CREATE INDEX idx_articles_user_id ON articles(user_id);
CREATE INDEX idx_users_id ON users(id); -- 主键自动有索引

-- 优化 WHERE 条件
CREATE INDEX idx_articles_status ON articles(status);
```

### 案例3：覆盖索引

**问题**：查询需要回表

**优化前**：
```sql
CREATE INDEX idx_articles_status ON articles(status);

SELECT id, title, created_at 
FROM articles 
WHERE status = ''published'';
```

**优化后**：
```sql
-- 创建覆盖索引，包含所有查询列
CREATE INDEX idx_articles_status_cover 
ON articles(status, id, title, created_at);
```

## 索引维护

### 查看索引使用情况
```sql
-- PostgreSQL
SELECT 
  schemaname,
  tablename,
  indexname,
  idx_scan,
  idx_tup_read,
  idx_tup_fetch
FROM pg_stat_user_indexes
ORDER BY idx_scan;
```

### 删除无用索引
```sql
-- 删除从未使用的索引
DROP INDEX idx_unused;
```

### 重建索引
```sql
-- PostgreSQL
REINDEX INDEX idx_articles_status;

-- 或重建表的所有索引
REINDEX TABLE articles;
```

## 注意事项

### 1. 索引不是越多越好
- 每个索引都会占用空间
- 写入时需要维护索引
- 过多索引反而降低性能

### 2. 注意索引列顺序
```sql
-- 复合索引的列顺序很重要
CREATE INDEX idx_a_b ON table(a, b);

-- 可以用于：
WHERE a = 1
WHERE a = 1 AND b = 2

-- 不能用于：
WHERE b = 2  -- 只查询第二列
```

### 3. 避免索引失效
```sql
-- ❌ 在索引列上使用函数
WHERE YEAR(created_at) = 2024

-- ✅ 使用范围查询
WHERE created_at >= ''2024-01-01'' 
  AND created_at < ''2025-01-01''
```

## 总结
索引优化需要根据实际查询模式来设计。使用 EXPLAIN 分析查询计划，针对性地创建索引，并定期维护索引健康状态。',
'Markdown', 'Approved', CURRENT_TIMESTAMP - INTERVAL '2 hours', CURRENT_TIMESTAMP - INTERVAL '2 hours', CURRENT_TIMESTAMP - INTERVAL '2 hours', '数据库索引优化技巧', 412, gen_random_uuid()::varchar, (SELECT uuid FROM users WHERE id = 2), (SELECT uuid FROM categorys WHERE id = 5), false);

-- ========================================
-- 重置序列
-- ========================================
SELECT setval('categorys_id_seq', (SELECT MAX(id) FROM categorys));
SELECT setval('users_id_seq', (SELECT MAX(id) FROM users));
SELECT setval('admins_id_seq', (SELECT MAX(id) FROM admins));
SELECT setval('articles_id_seq', (SELECT MAX(id) FROM articles));

-- ========================================
-- 数据插入完成
-- ========================================
