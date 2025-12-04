# Simple Blog Docker 部署指南

## 📋 部署步骤

### 1. 准备发布文件

将前后端编译后的内容复制到 `deploy` 目录（与 `docker-compose.yml` 同级）：

```
deploy/
├── backend-publish/      # 后端发布文件
│   ├── Backend.dll
│   ├── appsettings.json
│   └── ...
├── frontend-publish/     # 前端构建文件
│   ├── index.html
│   ├── assets/
│   └── ...
├── docker-compose.yml
├── test_data.sql
└── .env
```

#### 后端发布命令
```bash
cd backend
dotnet publish -c Release -o ../deploy/backend-publish
```

#### 前端构建命令
```bash
cd frontend
npm run build
# 将 dist 目录内容复制到 ../deploy/frontend-publish/
```

### 2. 配置环境变量

编辑 `deploy/.env` 文件，确保配置正确：

```bash
# 数据库配置
POSTGRES_DB=simple_blog
POSTGRES_USER=pguser
POSTGRES_PASSWORD=pgpwd
POSTGRES_PORT=5433

# 数据库连接字符串（容器内部使用 postgres:5433）
DB_CONNECTION_STRING=Host=postgres;Port=5433;Database=simple_blog;Username=pguser;Password=pgpwd;...

# 后端配置
BACKEND_PORT=5001
APP_URLS=http://0.0.0.0:8080

# 前端配置
FRONTEND_PORT=3000

# JWT 配置
JWT_SECRET_KEY=YourProductionSecretKey...
JWT_ISSUER=SimpleBlogAPI
JWT_AUDIENCE=SimpleBlogClient
JWT_KEY_ID=simple-blog-jwt-key-prod
```

### 3. 启动 Docker 服务

```bash
cd deploy
docker-compose up -d
```

等待所有服务启动完成（约 10-15 秒）。

### 4. 验证服务状态

```bash
docker-compose ps
```

确保所有服务状态为 `Up` 或 `healthy`。

### 5. 手动导入测试数据

**重要说明**：`test_data.sql` 不会自动导入，需要在服务启动后手动导入。

#### 方法1：使用 docker exec（推荐）

```bash
# 在 deploy 目录下执行
docker exec -i simple_blog_postgres psql -U pguser -d simple_blog -p 5433 < test_data.sql
```

#### 方法2：进入容器手动导入

```bash
# 1. 复制 SQL 文件到容器
docker cp test_data.sql simple_blog_postgres:/tmp/test_data.sql

# 2. 进入容器
docker exec -it simple_blog_postgres psql -U pguser -d simple_blog -p 5433

# 3. 在 psql 中执行
\i /tmp/test_data.sql

# 4. 退出
\q
```

#### 方法3：使用 psql 客户端（如果本地安装了 PostgreSQL）

```bash
psql -h localhost -p 5433 -U pguser -d simple_blog -f test_data.sql
# 输入密码：pgpwd
```

### 6. 验证数据导入

```bash
# 进入数据库
docker exec -it simple_blog_postgres psql -U pguser -d simple_blog -p 5433

# 查看表数据
SELECT COUNT(*) FROM articles;
SELECT COUNT(*) FROM categorys;
SELECT COUNT(*) FROM users;

# 退出
\q
```

### 7. 访问应用

- **前端应用**: http://localhost:3000
- **后端 API**: http://localhost:5001
- **API 文档**: http://localhost:5001/swagger

## 🔧 常用命令

### 查看日志
```bash
# 查看所有服务日志
docker-compose logs -f

# 查看特定服务日志
docker-compose logs -f backend
docker-compose logs -f frontend
docker-compose logs -f postgres
```

### 重启服务
```bash
# 重启所有服务
docker-compose restart

# 重启特定服务
docker-compose restart backend
```

### 停止服务
```bash
# 停止所有服务
docker-compose down

# 停止并删除数据卷（谨慎使用！）
docker-compose down -v
```

### 重新构建
```bash
# 重新构建并启动
docker-compose up -d --build

# 重新构建特定服务
docker-compose build backend
docker-compose up -d backend
```

## 📊 测试数据说明

`test_data.sql` 包含以下测试数据：

- **5个分类**：技术、生活、编程、前端、后端
- **2个用户**：testuser (test@example.com)、author (author@example.com) - 密码：Aa123456
- **1个管理员**：超级管理员 (admin@example.com) - 密码：Aa123456
- **15篇文章**：涵盖各种技术主题的示例文章

## ⚠️ 注意事项

### 为什么不自动导入测试数据？

1. **表结构创建顺序**：PostgreSQL 初始化脚本在 EF Core 创建表之前执行
2. **灵活性**：手动导入允许你选择是否需要测试数据
3. **生产环境**：生产环境通常不需要测试数据

### ⚠️ 重要：导入测试数据后需要重启后端

**问题现象**：导入测试数据后，访问 `/api/categories` 返回空数组 `[]`

**原因**：后端启动时会缓存分类数据。如果在后端启动后才导入测试数据，后端缓存的是空数据。

**解决方案**：导入测试数据后，重启后端服务清除缓存

```bash
# 导入测试数据
docker exec -i simple_blog_postgres psql -U pguser -d simple_blog -p 5433 < test_data.sql

# 重启后端清除缓存
docker-compose restart backend

# 等待几秒后测试
curl http://localhost:5001/api/categories
```

**推荐部署顺序**：
1. 启动 Docker 服务
2. 立即导入测试数据（后端还在初始化中）
3. 等待所有服务启动完成
4. 如果 API 返回空数据，重启后端

### 端口说明

- **POSTGRES_PORT=5433**：宿主机访问端口（避免与本地 PostgreSQL 5432 冲突）
- **PGPORT=5433**：容器内部 PostgreSQL 监听端口
- **DB_CONNECTION_STRING Port=5433**：后端连接容器内部端口

### 数据持久化

数据库数据存储在 Docker 卷 `deploy_postgres_data` 中，即使容器重启数据也不会丢失。

要完全清除数据：
```bash
docker-compose down -v
```

## 🐛 故障排查

### 后端无法连接数据库

1. 检查 PostgreSQL 是否健康：
```bash
docker-compose ps
```

2. 检查数据库连接字符串：
```bash
docker-compose logs backend | grep "数据库"
```

3. 手动测试连接：
```bash
docker exec -it simple_blog_postgres psql -U pguser -d simple_blog -p 5433
```

### 前端无法访问后端 API

1. 检查 Nginx 配置是否正确代理到后端
2. 查看前端日志：
```bash
docker-compose logs frontend
```

### 测试数据导入失败

1. 确保表结构已创建（后端启动后会自动创建）
2. 检查 SQL 文件路径是否正确
3. 查看错误信息并修复 SQL 语法问题

## 📚 相关文件

- `docker-compose.yml` - Docker 编排配置
- `Dockerfile.backend` - 后端镜像构建文件
- `Dockerfile.frontend` - 前端镜像构建文件
- `nginx.conf` - Nginx 配置文件
- `.env` - 环境变量配置（不提交到 Git）
- `.env.example` - 环境变量模板
- `test_data.sql` - 测试数据脚本

## 🚀 生产环境部署建议

1. **修改默认密码**：更改数据库密码和 JWT 密钥
2. **使用 HTTPS**：配置 SSL 证书
3. **备份数据**：定期备份数据库
4. **监控日志**：使用日志聚合工具
5. **资源限制**：在 docker-compose.yml 中配置资源限制

```yaml
services:
  backend:
    deploy:
      resources:
        limits:
          cpus: '1'
          memory: 512M
```
