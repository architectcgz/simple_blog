/**
 * JWT 工具类
 * 用于解析和验证 JWT Token
 */

interface JwtPayload {
  sub?: string // 用户ID或用户名
  role?: string // 用户角色（简短格式）
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'?: string // ASP.NET Core ClaimTypes.Role 签名
  exp?: number // 过期时间
  iat?: number // 签发时间
  [key: string]: any // 其他自定义字段
}

/**
 * 解析 JWT Token
 * @param token JWT token 字符串
 * @returns 解析后的 payload 对象，解析失败返回 null
 */
export function parseJwt(token: string | null): JwtPayload | null {
  if (!token) {
    return null
  }

  try {
    // JWT 格式: header.payload.signature
    const parts = token.split('.')
    if (parts.length !== 3) {
      return null
    }

    // 解码 payload (base64url)
    const payloadPart = parts[1]
    if (!payloadPart) {
      return null
    }
    const base64 = payloadPart.replace(/-/g, '+').replace(/_/g, '/')
    const jsonPayload = decodeURIComponent(
      atob(base64)
        .split('')
        .map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
        .join('')
    )

    return JSON.parse(jsonPayload)
  } catch (error) {
    console.error('Failed to parse JWT:', error)
    return null
  }
}

/**
 * 检查 Token 是否过期
 * @param token JWT token 字符串
 * @returns true 表示已过期，false 表示未过期
 */
export function isTokenExpired(token: string | null): boolean {
  const payload = parseJwt(token)
  if (!payload || !payload.exp) {
    return true
  }

  // exp 是秒级时间戳，需要转换为毫秒
  const expirationTime = payload.exp * 1000
  return Date.now() >= expirationTime
}

/**
 * 获取 Token 中的用户角色
 * @param token JWT token 字符串
 * @returns 用户角色，如 'Admin', 'User' 等
 */
export function getTokenRole(token: string | null): string | null {
  const payload = parseJwt(token)
  if (!payload) {
    return null
  }
  
  // 支持多种角色字段格式
  return (
    payload.role || 
    payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ||
    null
  )
}

/**
 * 检查用户是否为管理员
 * @param token JWT token 字符串
 * @returns true 表示是管理员
 */
export function isAdmin(token: string | null): boolean {
  const role = getTokenRole(token)
  return role === 'admin' || role === 'Admin'
}

/**
 * 获取 Token 中的用户信息
 * @param token JWT token 字符串
 * @returns 用户信息对象
 */
export function getTokenUser(token: string | null): { id?: string; username?: string; role?: string } | null {
  const payload = parseJwt(token)
  if (!payload) {
    return null
  }

  return {
    id: payload.sub || payload.userId || payload.id,
    username: payload.username || payload.name,
    role: payload.role
  }
}
