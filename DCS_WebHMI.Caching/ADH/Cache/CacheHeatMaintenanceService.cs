// DCS_WebHMI.Cache.ADH/CacheHeatMaintenanceService.cs
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Cache.ADH
{
    /// <summary>
    /// 缓存热度维护服务 - 定时更新冷热状态
    /// </summary>
    public class CacheHeatMaintenanceService : BackgroundService, ITransientDependency
    {
        private readonly ICacheAccessStatisticsService _statisticsService;
        private readonly ILogger<CacheHeatMaintenanceService> _logger;

        // 每天凌晨2点执行
        private readonly TimeSpan _executeTime = new TimeSpan(2, 0, 0);

        public CacheHeatMaintenanceService(
            ICacheAccessStatisticsService statisticsService,
            ILogger<CacheHeatMaintenanceService> logger)
        {
            _statisticsService = statisticsService;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("缓存热度维护服务已启动");

            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var nextRun = now.Date.Add(_executeTime);
                if (now > nextRun)
                {
                    nextRun = nextRun.AddDays(1);
                }

                var delay = nextRun - now;
                _logger.LogInformation("下次热度维护时间: {NextRun}, 等待 {Delay}", nextRun, delay);

                await Task.Delay(delay, stoppingToken);

                if (!stoppingToken.IsCancellationRequested)
                {
                    await PerformMaintenanceAsync();
                }
            }
        }

        private async Task PerformMaintenanceAsync()
        {
            _logger.LogInformation("========== 开始执行缓存热度维护 ==========");

            try
            {
                // 1. 更新热度状态
                await _statisticsService.UpdateHeatStatusAsync();

                // 2. 清理过期统计数据（保留30天）
                await _statisticsService.CleanupOldStatisticsAsync(30);

                // 3. 获取热点数据报告
                var hotData = await _statisticsService.GetAccessFrequencyAsync(50);
                _logger.LogInformation("热点数据Top5:");
                foreach (var kv in hotData.Take(5))
                {
                    _logger.LogInformation("  {Key}: {Frequency} 次/天", kv.Key, kv.Value);
                }

                _logger.LogInformation("缓存热度维护完成");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "缓存热度维护失败");
            }
        }
    }
}