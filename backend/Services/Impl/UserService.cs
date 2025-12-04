using AutoMapper;
using Backend.Exceptions;
using Backend.Models.DTOs.User.Requests;
using Backend.Models.DTOs.User.Responses;
using Backend.Repository;
using Backend.Repository.Entities;
using Backend.Utils;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class UserService(BlogDbContext context, IMapper mapper, IJwtService jwtService) : IUserService
{
    public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
    {
        // 检查邮箱是否已存在
        if (await context.Users.AnyAsync(u => u.Email == request.Email))
        {
            throw new AlreadyExistsException("用户", "邮箱", request.Email);
        }

        // 从邮箱生成用户名（取邮箱 @ 前的部分）
        var username = request.Email.Split('@')[0];
        
        // 如果用户名已存在，添加随机后缀
        var baseUsername = username;
        var counter = 1;
        while (await context.Users.AnyAsync(u => u.Username == username))
        {
            username = $"{baseUsername}{counter}";
            counter++;
        }

        // 创建新用户
        var user = new User
        {
            Uuid = UuidGenerator.Generate(),
            Username = username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            NickName = request.NickName ?? username,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        // 生成 JWT Token
        var token = jwtService.GenerateUserToken(user.Uuid, user.Username);
        var userDto = mapper.Map<UserResponse>(user);

        return new LoginResponse
        {
            Token = token,
            User = userDto
        };
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        // 通过邮箱查找用户
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email && !u.IsDeleted);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("邮箱或密码错误");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("账号已被禁用");
        }

        // 生成 JWT Token
        var token = jwtService.GenerateUserToken(user.Uuid, user.Username);
        var userDto = mapper.Map<UserResponse>(user);

        return new LoginResponse
        {
            Token = token,
            User = userDto
        };
    }

    public async Task<UserResponse?> GetUserByUuidAsync(string uuid)
    {
        return await context.Users
            .AsNoTracking()
            .Where(u => u.Uuid == uuid && !u.IsDeleted)
            .Select(u => new UserResponse
            {
                Uuid = u.Uuid,
                Username = u.Username,
                Email = u.Email,
                NickName = u.NickName,
                Bio = u.Bio,
                AvatarUrl = u.AvatarUrl,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<UserResponse?> GetUserByUsernameAsync(string username)
    {
        return await context.Users
            .AsNoTracking()
            .Where(u => u.Username == username && !u.IsDeleted)
            .Select(u => new UserResponse
            {
                Uuid = u.Uuid,
                Username = u.Username,
                Email = u.Email,
                NickName = u.NickName,
                Bio = u.Bio,
                AvatarUrl = u.AvatarUrl,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task UpdateUserAsync(string uuid, UpdateUserRequest request)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Uuid == uuid && !u.IsDeleted);
        if (user == null)
        {
            throw new NotFoundException("用户", uuid);
        }

        if (!string.IsNullOrEmpty(request.NickName))
        {
            user.NickName = request.NickName;
        }

        if (!string.IsNullOrEmpty(request.Bio))
        {
            user.Bio = request.Bio;
        }

        if (!string.IsNullOrEmpty(request.AvatarUrl))
        {
            user.AvatarUrl = request.AvatarUrl;
        }

        user.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
    }
}
