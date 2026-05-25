// DCS_WebHMI.Domain/ADH/Cache/AutoCacheSaveService.cs
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Cache.ADH
{
    /// <summary>
    /// 定时自动保存缓存服务（运行时定期保存）
    /// </summary>
    public class AutoCacheSaveService : BackgroundService, ITransientDependency
    {
        private readonly CachePersistenceService _cachePersistence;
        private readonly ILogger<AutoCacheSaveService> _logger;

        // 保存间隔（默认15分钟）
        private const int SAVE_INTERVAL_MINUTES = 15;

        public AutoCacheSaveService(
            CachePersistenceService cachePersistence,
            ILogger<AutoCacheSaveService> logger)
        {
            _cachePersistence = cachePersistence;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("自动缓存保存服务已启动，间隔: {Interval}分钟", SAVE_INTERVAL_MINUTES);

            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(SAVE_INTERVAL_MINUTES));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    _logger.LogDebug("开始定时保存缓存...");
                    await _cachePersistence.PersistCachePeriodicallyAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "定时保存缓存失败");
                }
            }
        }
    }
}