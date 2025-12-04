using Backend;
using Backend.Services;
using Backend.Services.Impl;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Backend.Repository;
using Backend.Repository.Entities;
using Backend.Config;
using Backend.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// 加载环境变量（生产环境）
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production")
{
    EnvironmentConfig.LoadEnvFile();
}

// 检查是否是管理员CLI命令
if (args.Length > 0 && args[0] == "admin")
{
    var exitCode = await BlogAdminCli.Main(args);
    Environment.Exit(exitCode);
}

var builder = WebApplication.CreateBuilder(args);

// 替换配置中的环境变量占位符
EnvironmentConfig.ReplaceEnvironmentVariables(builder.Configuration);


builder.Services.AddControllers(options =>
{
    // 添加全局异常过滤器
    options.Filters.Add<GlobalExceptionFilter>();
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddOpenApi();

//EFCore
var connectionString = builder.Configuration.GetConnectionString("PostgresSql");
builder.Services.AddDbContext<BlogDbContext>(options =>
    options.UseNpgsql(connectionString));

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// JWT配置（必须在使用前注册）
builder.Services.Configure<JwtConfig>(builder.Configuration.GetSection("JwtConfig"));

// 缓存配置
builder.Services.Configure<CacheConfig>(builder.Configuration.GetSection("CacheConfig"));

// 添加内存缓存
builder.Services.AddMemoryCache();

// 注入service
builder.Services.AddSingleton<ICacheService, CacheService>();
builder.Services.AddScoped<IArticleService, ArticleService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IUserService, UserService>();

// 注册后台服务
builder.Services.AddHostedService<ArticleViewCleanupService>();

// 配置JWT认证
var jwtConfig = builder.Configuration.GetSection("JwtConfig").Get<JwtConfig>() 
                ?? throw new InvalidOperationException("JwtConfig 配置未找到");

if (string.IsNullOrEmpty(jwtConfig.Key))
{
    throw new InvalidOperationException("JWT密钥未配置。请在配置文件中设置 JwtConfig:Key");
}

var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.Key));
signingKey.KeyId = Convert.ToBase64String(Encoding.UTF8.GetBytes(jwtConfig.KeyId));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtConfig.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtConfig.Audience,
        ValidateLifetime = true,
        IssuerSigningKey = signingKey,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero // 移除默认的5分钟时钟偏移，token过期立即失效
    };
    
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            // 从Authorization header获取token
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                context.Token = authHeader.Substring("Bearer ".Length).Trim();
            }
            return Task.CompletedTask;
        },
        OnAuthenticationFailed = context =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Append("Token-Expired", "true");
            }
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync("{\"message\":\"未授权访问\"}");
        }
    };
});

builder.Services.AddAuthorization();

// 配置跨域，允许前端访问
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .WithOrigins("http://localhost:3000")
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// 仅在生产环境启用 HTTPS 重定向
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 数据库初始化（仅确保数据库存在，不自动创建管理员）
// 使用 CLI 工具创建管理员: dotnet run -- admin create --username admin --password admin123
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
    try
    {
        db.Database.EnsureCreated();
        Console.WriteLine("数据库已就绪");
        
        // 检查是否有管理员账号
        if (!db.Admins.Any())
        {
            Console.WriteLine("警告: 当前没有管理员账号");
            Console.WriteLine("请使用以下命令创建管理员:");
            Console.WriteLine("  dotnet run -- admin create --username admin --password admin123");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"数据库初始化错误: {ex.Message}");
    }
}

app.Run();
