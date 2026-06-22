using Downloader.Manager;
using System.Net;
using System.Text;

namespace Downloader.QueueService;

internal partial class TileDownloadTask(
    ILoggerFactory loggerFactory,
    int level,
    int x,
    int y,
    TileDownloadPlan plan,
    IHttpClientFactory httpClientFactory)
{
    public async ValueTask DoGetAsync(CancellationToken token)
    {
        var logger = loggerFactory.CreateLogger<TileDownloadTask>();

        if (logger.IsEnabled(LogLevel.Debug))
        {
            logger.LogDebug("正在处理瓦片({level}/{x},{y}）,线程[{thread}]。", level, x, y, Environment.CurrentManagedThreadId);
        }
        if (!plan.Override)
        {
            if (File.Exists(plan.DataDirectory + $@"\{level}\{x}\{y}.0"))
            {
                Log空瓦片LevelXY已存在(logger, level, x, y);
                return;
            }

            var fileInfo = new FileInfo(plan.DataDirectory + $"\\{level}\\{x}\\{y}.{plan.FileFormat}");
            if (fileInfo.Exists)
            {
                if (fileInfo.Length > 0)
                {
                    if (logger.IsEnabled(LogLevel.Debug))
                    {
                        logger.LogDebug("瓦片({level}/{x},{y}）已存在。", level, x, y);
                    }
                    return;
                }
            }
        }

        int googleY = (int)Math.Pow(2, level) - y - 1;
        _ = Directory.CreateDirectory(plan.DataDirectory + $"\\{level}\\{x}");
        HttpResponseMessage response;
        try
        {
            var sb = new StringBuilder(plan.TileUrlTemplate);
            sb.Replace("{level}", level.ToString());
            sb.Replace("{x}", x.ToString());
            sb.Replace("{y}", y.ToString());
            sb.Replace("{googleY}", googleY.ToString());

            var client = httpClientFactory.CreateClient();
            response = await client.GetAsync(sb.ToString(), token);
            if (response.StatusCode != HttpStatusCode.OK)
            {
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    if (logger.IsEnabled(LogLevel.Debug))
                    {
                        logger.LogDebug("服务器上没有瓦片({level}/{x},{y}）", level, x, y);
                    }
                    File.Create(plan.DataDirectory + $"\\{level}\\{x}\\{y}.0").Close();
                }
                else
                {
                    logger.LogWarning("获取瓦片({level}/{x},{y}）时，服务器返回错误。", level, x, y);
                    //Debug.Fail("调试服务器错误问题");
                }
                return;
            }
        }
        catch (HttpRequestException httpEx)
        {
            logger.LogWarning("获取HTTP远端响应时发生错误。消息是{message}", httpEx.Message);
            return;
        }
        catch (TaskCanceledException)
        {
            logger.LogInformation("任务已取消");
            return;
        }
        catch (Exception ex)
        {
            logger.LogError("在向远端发送HTTP请求时发生错误。消息是{message}", ex.Message);
            throw;
        }


        await using var file = File.Create(plan.DataDirectory + $"\\{level}\\{x}\\{y}.{plan.FileFormat}");
        await response.Content.CopyToAsync(file, token);
        file.Close();
        if (logger.IsEnabled(LogLevel.Debug))
        {
            logger.LogDebug("已下载瓦片({level}/{x},{y}）", level, x, y);
        }
        file.Dispose();
    }

    [LoggerMessage(LogLevel.Debug, "空瓦片({level}/{x},{y}）已存在。")]
    static partial void Log空瓦片LevelXY已存在(ILogger<TileDownloadTask> logger, int level, int x, int y);
}
