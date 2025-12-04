using Backend.Repository;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

/// <summary>
/// 文章访问记录清理服务 - 定期删除30天前的访问记录
/// </summary>
public class ArticleViewCleanupService(
    IServiceProvider serviceProvider,
    ILogger<ArticleViewCleanupService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("文章访问记录清理服务已启动");
        
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // 每天凌晨3点执行清理
                var now = DateTime.Now;
                var nextRun = new DateTime(now.Year, now.Month, now.Day, 3, 0, 0);
                if (now > nextRun)
                {
                    nextRun = nextRun.AddDays(1);
                }
                
                var delay = nextRun - now;
                logger.LogInformation("下次清理时间: {NextRun}", nextRun);
                
                await Task.Delay(delay, stoppingToken);
                
                // 执行清理
                await CleanupOldRecords(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "清理文章访问记录时发生错误");
                // 发生错误后等待1小时再重试
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
    
    private async Task CleanupOldRecords(CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
        
        // 删除30天前的记录
        var cutoffDate = DateTime.UtcNow.AddDays(-30);
        
        var deletedCount = await context.ArticleViews
            .Where(v => v.ViewedAt < cutoffDate)
            .ExecuteDeleteAsync(cancellationToken);
        
        logger.LogInformation("已清理 {Count} 条30天前的文章访问记录", deletedCount);
    }
}
