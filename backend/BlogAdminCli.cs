using Backend.Repository;
using Backend.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Backend;

/// <summary>
/// 博客管理员命令行工具
/// 使用方法:
/// dotnet run --project backend -- admin create --email admin@example.com --password admin123 [--username 管理员]
/// dotnet run --project backend -- admin list
/// dotnet run --project backend -- admin reset-password --email admin@example.com --password newpass123
/// dotnet run --project backend -- admin delete --email admin@example.com
/// </summary>
public class BlogAdminCli
{
    public static async Task<int> Main(string[] args)
    {
        // 检查是否是管理员命令
        if (args.Length == 0 || args[0] != "admin")
        {
            // 不是管理员命令，返回0让正常的Web应用启动
            return 0;
        }

        // 处理管理员命令
        return await HandleAdminCommandAsync(args.Skip(1).ToArray());
    }

    /// <summary>
    /// 处理管理员命令
    /// </summary>
    public static async Task<int> HandleAdminCommandAsync(string[] args)
    {
        try
        {
            var services = BuildServices();
            
            using var scope = services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<BlogDbContext>();

            // 确保数据库已创建
            await dbContext.Database.EnsureCreatedAsync();

            if (args.Length == 0)
            {
                ShowHelp();
                return 1;
            }

            var command = args[0].ToLower();
            
            switch (command)
            {
                case "create":
                    return await HandleCreateAdminAsync(args, dbContext);
                
                case "list":
                    return await HandleListAdminsAsync(dbContext);
                
                case "reset-password":
                    return await HandleResetPasswordAsync(args, dbContext);
                
                case "delete":
                    return await HandleDeleteAdminAsync(args, dbContext);
                
                default:
                    Console.WriteLine($"未知命令: {command}");
                    ShowHelp();
                    return 1;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"执行命令时发生错误: {ex.Message}");
            Console.WriteLine($"详细信息: {ex}");
            return 1;
        }
    }

    /// <summary>
    /// 处理创建管理员命令
    /// </summary>
    private static async Task<int> HandleCreateAdminAsync(string[] args, BlogDbContext dbContext)
    {
        var email = GetArgValue(args, "--email");
        var password = GetArgValue(args, "--password");
        var username = GetArgValue(args, "--username") ?? "管理员";

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            Console.WriteLine("缺少必要参数 --email 和 --password");
            Console.WriteLine("用法: admin create --email <邮箱> --password <密码> [--username <昵称>]");
            return 1;
        }

        // 检查邮箱是否已存在
        var existingAdmin = await dbContext.Admins
            .FirstOrDefaultAsync(a => a.Email == email);
        
        if (existingAdmin != null)
        {
            Console.WriteLine($"邮箱 '{email}' 已存在");
            return 1;
        }

        Console.WriteLine($"正在创建管理员: {email} ({username})");
        
        var admin = new Admin
        {
            Uuid = Utils.UuidGenerator.Generate(),
            Email = email,
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        dbContext.Admins.Add(admin);
        await dbContext.SaveChangesAsync();

        Console.WriteLine("管理员创建成功!");
        Console.WriteLine($"   邮箱: {email}");
        Console.WriteLine($"   昵称: {username}");
        Console.WriteLine($"   UUID: {admin.Uuid}");
        
        return 0;
    }

    /// <summary>
    /// 处理列出管理员命令
    /// </summary>
    private static async Task<int> HandleListAdminsAsync(BlogDbContext dbContext)
    {
        var admins = await dbContext.Admins.ToListAsync();
        
        Console.WriteLine($"共找到 {admins.Count} 个管理员用户:");
        Console.WriteLine();
        
        foreach (var admin in admins)
        {
            Console.WriteLine($"邮箱: {admin.Email}");
            Console.WriteLine($"昵称: {admin.Username}");
            Console.WriteLine($"UUID: {admin.Uuid}");
            Console.WriteLine($"创建时间: {admin.CreatedAt:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"更新时间: {admin.UpdatedAt:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine("".PadRight(50, '-'));
        }
        
        return 0;
    }

    /// <summary>
    /// 处理重置密码命令
    /// </summary>
    private static async Task<int> HandleResetPasswordAsync(string[] args, BlogDbContext dbContext)
    {
        var email = GetArgValue(args, "--email");
        var password = GetArgValue(args, "--password");

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            Console.WriteLine("缺少必要参数 --email 和 --password");
            Console.WriteLine("用法: admin reset-password --email <邮箱> --password <新密码>");
            return 1;
        }

        var admin = await dbContext.Admins
            .FirstOrDefaultAsync(a => a.Email == email);
        
        if (admin == null)
        {
            Console.WriteLine($"未找到邮箱为 '{email}' 的管理员");
            return 1;
        }

        // 重置密码
        admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        admin.UpdatedAt = DateTime.UtcNow;
        
        await dbContext.SaveChangesAsync();

        Console.WriteLine("管理员密码重置成功!");
        Console.WriteLine($"   邮箱: {email}");
        
        return 0;
    }

    /// <summary>
    /// 处理删除管理员命令
    /// </summary>
    private static async Task<int> HandleDeleteAdminAsync(string[] args, BlogDbContext dbContext)
    {
        var email = GetArgValue(args, "--email");

        if (string.IsNullOrEmpty(email))
        {
            Console.WriteLine("缺少必要参数 --email");
            Console.WriteLine("用法: admin delete --email <邮箱>");
            return 1;
        }

        var admin = await dbContext.Admins
            .FirstOrDefaultAsync(a => a.Email == email);
        
        if (admin == null)
        {
            Console.WriteLine($"未找到邮箱为 '{email}' 的管理员");
            return 1;
        }

        // 确认删除
        Console.Write($"确定要删除管理员 '{email}' ({admin.Username}) 吗? (y/N): ");
        var confirmation = Console.ReadLine();
        
        if (confirmation?.ToLower() != "y")
        {
            Console.WriteLine("操作已取消");
            return 1;
        }

        dbContext.Admins.Remove(admin);
        await dbContext.SaveChangesAsync();

        Console.WriteLine("管理员删除成功!");
        
        return 0;
    }

    /// <summary>
    /// 获取参数值
    /// </summary>
    private static string? GetArgValue(string[] args, string argName)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i].Equals(argName, StringComparison.OrdinalIgnoreCase))
            {
                return args[i + 1];
            }
        }
        return null;
    }

    /// <summary>
    /// 显示帮助信息
    /// </summary>
    private static void ShowHelp()
    {
        Console.WriteLine("博客管理员命令行工具");
        Console.WriteLine();
        Console.WriteLine("用法:");
        Console.WriteLine("  admin create --email <邮箱> --password <密码> [--username <昵称>]");
        Console.WriteLine("  admin list");
        Console.WriteLine("  admin reset-password --email <邮箱> --password <新密码>");
        Console.WriteLine("  admin delete --email <邮箱>");
        Console.WriteLine();
        Console.WriteLine("示例:");
        Console.WriteLine("  admin create --email admin@example.com --password admin123 --username 超级管理员");
        Console.WriteLine("  admin list");
        Console.WriteLine("  admin reset-password --email admin@example.com --password newpass123");
        Console.WriteLine("  admin delete --email admin@example.com");
    }

    /// <summary>
    /// 构建服务容器
    /// </summary>
    private static IServiceProvider BuildServices()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var services = new ServiceCollection();

        // 添加配置
        services.AddSingleton<IConfiguration>(configuration);

        // 添加日志
        services.AddLogging(builder => builder.AddConsole());

        // 添加数据库上下文
        var connectionString = configuration.GetConnectionString("PostgresSql");
        services.AddDbContext<BlogDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services.BuildServiceProvider();
    }
}
