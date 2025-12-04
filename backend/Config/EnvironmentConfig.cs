namespace Backend.Config;

/// <summary>
/// 环境变量配置帮助类
/// </summary>
public static class EnvironmentConfig
{
    /// <summary>
    /// 加载.env文件到环境变量
    /// </summary>
    public static void LoadEnvFile(string? envFilePath = null)
    {
        // 默认使用 deploy/.env 文件
        envFilePath ??= Path.Combine(Directory.GetCurrentDirectory(), "..", "deploy", ".env");

        if (!File.Exists(envFilePath))
        {
            Console.WriteLine($"警告: .env文件不存在: {envFilePath}");
            return;
        }

        foreach (var line in File.ReadAllLines(envFilePath))
        {
            // 跳过空行和注释
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('#'))
                continue;

            var parts = line.Split('=', 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
                continue;

            var key = parts[0].Trim();
            var value = parts[1].Trim();

            // 设置环境变量
            Environment.SetEnvironmentVariable(key, value);
        }

        Console.WriteLine($"成功加载环境变量文件: {envFilePath}");
    }

    /// <summary>
    /// 替换配置中的环境变量占位符
    /// </summary>
    public static void ReplaceEnvironmentVariables(IConfiguration configuration)
    {
        var configRoot = configuration as IConfigurationRoot;
        if (configRoot == null) return;

        foreach (var provider in configRoot.Providers)
        {
            if (provider is not Microsoft.Extensions.Configuration.Json.JsonConfigurationProvider jsonProvider)
                continue;

            var data = new Dictionary<string, string?>();
            
            // 获取所有配置项
            foreach (var key in GetAllKeys(configuration))
            {
                var value = configuration[key];
                if (value != null && value.Contains("${") && value.Contains("}"))
                {
                    // 替换环境变量占位符
                    var replaced = ReplaceEnvVariables(value);
                    data[key] = replaced;
                }
            }

            // 更新配置
            foreach (var kvp in data)
            {
                configuration[kvp.Key] = kvp.Value;
            }
        }
    }

    private static IEnumerable<string> GetAllKeys(IConfiguration configuration, string? prefix = null)
    {
        foreach (var child in configuration.GetChildren())
        {
            var key = prefix == null ? child.Key : $"{prefix}:{child.Key}";
            
            if (child.Value != null)
            {
                yield return key;
            }

            foreach (var subKey in GetAllKeys(child, key))
            {
                yield return subKey;
            }
        }
    }

    private static string ReplaceEnvVariables(string value)
    {
        var result = value;
        var startIndex = 0;

        while (true)
        {
            var start = result.IndexOf("${", startIndex, StringComparison.Ordinal);
            if (start == -1) break;

            var end = result.IndexOf("}", start, StringComparison.Ordinal);
            if (end == -1) break;

            var varName = result.Substring(start + 2, end - start - 2);
            var envValue = Environment.GetEnvironmentVariable(varName);

            if (envValue != null)
            {
                result = result.Substring(0, start) + envValue + result.Substring(end + 1);
                startIndex = start + envValue.Length;
            }
            else
            {
                Console.WriteLine($"警告: 环境变量 {varName} 未设置");
                startIndex = end + 1;
            }
        }

        return result;
    }
}
