# Simple Blog

一个基于 .NET 9 和 Vue 3 的现代化博客系统。

## 项目结构

```
simple_blog/
├── backend/           # .NET 9 后端API
├── frontend/          # Vue 3 前端应用
├── deploy/            # 部署配置文件
│   └── .env          # 环境变量（不提交到Git）
└── .env.example      # 环境变量模板
```

## 快速开始

### 1. 环境要求

**后端：**
- .NET 9 SDK
- PostgreSQL 14+

**前端：**
- Node.js 18+
- npm 或 pnpm

### 2. 配置环境

#### 复制环境变量模板
```bash
cp .env.example deploy/.env
```

#### 编辑环境变量
```bash
# 编辑 deploy/.env 文件
nano deploy/.env
```

#### 后端配置变量
- `APP_URLS` - 后端应用监听地址和端口（如：`http://localhost:5000;https://localhost:5001`）
- `DB_CONNECTION_STRING` - PostgreSQL数据库连接字符串
- `JWT_SECRET_KEY` - JWT签名密钥（至少32字符）
- `JWT_ISSUER` - JWT签发者
- `JWT_AUDIENCE` - JWT受众
- `JWT_KEY_ID` - JWT密钥ID

#### 前端配置变量
- `VITE_PORT` - 前端开发服务器端口（默认：3000）
- `VITE_API_BASE_URL` - API基础URL（开发环境留空，生产环境填写完整API地址）
- `VITE_API_PROXY_TARGET` - 后端API代理目标（仅开发环境，如：`http://localhost:5000`）
- `VITE_APP_TITLE` - 应用标题
- `VITE_APP_DESCRIPTION` - 应用描述

### 3. 启动后端

```bash
cd backend

# 运行数据库迁移
dotnet ef database update

# 创建管理员账号
dotnet run -- admin create --email admin@example.com --password Admin123456 --username 管理员

# 启动应用
dotnet run
```

后端将在配置的端口启动（默认 `http://localhost:5000`）。

### 4. 启动前端

```bash
cd frontend

# 安装依赖
npm install

# 启动开发服务器
npm run dev
```

前端将在 `http://localhost:5173` 启动。

## 管理员CLI工具

后端提供了命令行工具来管理管理员账号：

```bash
cd backend

# 创建管理员
dotnet run -- admin create --email <邮箱> --password <密码> --username <昵称>

# 列出所有管理员
dotnet run -- admin list

# 重置密码
dotnet run -- admin reset --email <邮箱> --password <新密码>

# 删除管理员
dotnet run -- admin delete --email <邮箱>
```

详细说明请查看 [backend/ADMIN_CLI_GUIDE.md](./backend/ADMIN_CLI_GUIDE.md)

## 配置文件说明

### 后端配置
- `backend/appsettings.json` - 基础配置
- `backend/appsettings.Development.json` - 开发环境配置
- `backend/appsettings.Production.json` - 生产环境配置（使用环境变量）

### 环境变量
- `deploy/.env` - 实际环境变量（**不提交到Git**）
- `.env.example` - 环境变量模板（提交到Git）

## API文档

启动后端后访问 Swagger UI：
- 开发环境: `http://localhost:5000/swagger`

## 部署

### 🐳 Docker 部署（推荐）

使用 Docker Compose 实现一键部署，包含前端、后端和数据库。

#### 前置要求
- Docker 20.10+
- Docker Compose 2.0+
- 至少 2GB 可用内存
- 至少 5GB 可用磁盘空间

#### 快速开始

**1. 准备发布文件**

```bash
# 后端发布
cd backend
dotnet publish -c Release -o ../deploy/backend-publish

# 前端构建
cd ../frontend
npm run build
# 将 dist 目录内容复制到 ../deploy/frontend-publish/
```

**2. 配置环境变量**

编辑 `deploy/.env` 文件（参考 `.env.example`）：

```bash
# 数据库配置
POSTGRES_DB=simple_blog
POSTGRES_USER=pguser
POSTGRES_PASSWORD=pgpwd
POSTGRES_PORT=5433

# 后端配置
BACKEND_PORT=5001
FRONTEND_PORT=3001

# JWT 配置（生产环境请修改为强密码）
JWT_SECRET_KEY=YourProductionSecretKey...
```

**3. 启动服务**

```bash
cd deploy
docker-compose up -d
```

**4. 导入测试数据**

```bash
# 导入测试数据
docker exec -i simple_blog_postgres psql -U pguser -d simple_blog -p 5433 < test_data.sql

# 重启后端清除缓存
docker-compose restart backend
```

#### 访问地址
- **前端应用**: http://localhost:3001
- **后端 API**: http://localhost:5001
- **API 文档**: http://localhost:5001/swagger

#### 测试账号
- **管理员**: admin@example.com / Aa123456
- **普通用户**: test@example.com / Aa123456

#### ⚠️ 重要提示

**导入测试数据后需要重启后端**：后端启动时会缓存分类数据，导入数据后必须重启后端清除缓存，否则 API 会返回空数据。

详细部署说明请查看 [deploy/deploy.md](./deploy/deploy.md)

### 📦 手动部署

#### 后端部署

**方式一：使用 .env 文件**
1. 在服务器上配置 `deploy/.env` 文件
2. 设置环境变量：`export ASPNETCORE_ENVIRONMENT=Production`
3. 发布应用：`dotnet publish -c Release -o ./publish`
4. 运行应用：`cd publish && dotnet Backend.dll`

**方式二：使用系统环境变量**
```bash
export ASPNETCORE_ENVIRONMENT=Production
export APP_URLS="http://0.0.0.0:5000;https://0.0.0.0:5001"
export DB_CONNECTION_STRING="Host=...;Database=...;Username=...;Password=..."
export JWT_SECRET_KEY="YourProductionSecretKey"
export JWT_ISSUER="SimpleBlogAPI"
export JWT_AUDIENCE="SimpleBlogClient"
export JWT_KEY_ID="simple-blog-jwt-key"

dotnet run --environment Production
```

#### 前端部署

```bash
cd frontend

# 构建生产版本
npm run build

# dist 目录包含构建后的文件，可部署到任何静态文件服务器
```

## 技术栈

### 后端
- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- JWT Authentication
- BCrypt (密码加密)

### 前端
- Vue 3
- TypeScript
- Vite
- TailwindCSS
- Pinia (状态管理)
- Vue Router

## 安全注意事项

⚠️ **重要提醒**

1. **永远不要提交 `deploy/.env` 文件到版本控制**
2. **生产环境使用强密码和密钥**
3. **JWT密钥至少32个字符**
4. **定期更新依赖包**
5. **启用HTTPS（生产环境）**
6. **配置适当的CORS策略**

## 许可证

MIT License

## 联系方式

如有问题或建议，请提交Issue或Pull Request。
