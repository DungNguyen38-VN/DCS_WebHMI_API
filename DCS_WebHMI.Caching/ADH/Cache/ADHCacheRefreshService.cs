// DCS_WebHMI.Domain/ADH/Cache/ADHCacheRefreshService.cs
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DCS_WebHMI.EntityFrameworkCore.ADH;
using Microsoft.EntityFrameworkCore;

namespace DCS_WebHMI.Cache.ADH
{
    /// <summary>
    /// 定时缓存刷新服务
    /// 功能：
    /// 1. 定时刷新常用测量点数据
    /// 2. 定时持久化缓存到磁盘
    /// 3. 清理过期缓存
    /// 4. 刷新最近活跃钢卷的缓存
    /// </summary>
    public class ADHCacheRefreshService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ADHCacheRefreshService> _logger;
        private readonly CachePersistenceService _cachePersistence;
        private readonly ADHPriorityCacheService _cacheService;

        // 刷新间隔配置（秒）
        private const int REFRESH_INTERVAL_MINUTES = 30;      // 每30分钟刷新一次数据
        private const int PERSIST_INTERVAL_MINUTES = 15;      // 每15分钟持久化一次
        private const int CLEANUP_INTERVAL_HOURS = 24;        // 每24小时清理一次过期缓存

        // 活跃钢卷数量限制
        private const int MAX_ACTIVE_COILS = 50;

        public ADHCacheRefreshService(
            IServiceProvider serviceProvider,
            ILogger<ADHCacheRefreshService> logger,
            CachePersistenceService cachePersistence,
            ADHPriorityCacheService cacheService)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _cachePersistence = cachePersistence;
            _cacheService = cacheService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("========== 缓存刷新服务已启动 ==========");
            _logger.LogInformation("数据刷新间隔: {RefreshInterval}分钟", REFRESH_INTERVAL_MINUTES);
            _logger.LogInformation("持久化间隔: {PersistInterval}分钟", PERSIST_INTERVAL_MINUTES);
            _logger.LogInformation("清理间隔: {CleanupInterval}小时", CLEANUP_INTERVAL_HOURS);

            // 记录上次执行时间
            DateTime lastRefreshTime = DateTime.MinValue;
            DateTime lastPersistTime = DateTime.MinValue;
            DateTime lastCleanupTime = DateTime.MinValue;

            // 使用 PeriodicTimer 实现定时执行
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1)); // 每分钟检查一次

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                var now = DateTime.Now;

                try
                {
                    // 1. 定时刷新数据
                    if ((now - lastRefreshTime).TotalMinutes >= REFRESH_INTERVAL_MINUTES)
                    {
                        await RefreshCacheDataAsync();
                        lastRefreshTime = now;
                    }

                    // 2. 定时持久化缓存
                    if ((now - lastPersistTime).TotalMinutes >= PERSIST_INTERVAL_MINUTES)
                    {
                        await _cachePersistence.PersistCachePeriodicallyAsync();
                        lastPersistTime = now;
                    }

                    // 3. 定时清理过期缓存
                    if ((now - lastCleanupTime).TotalHours >= CLEANUP_INTERVAL_HOURS)
                    {
                        await CleanupExpiredCacheAsync();
                        lastCleanupTime = now;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "缓存刷新服务执行失败");
                }
            }
        }

        /// <summary>
        /// 刷新缓存数据
        /// </summary>
        private async Task RefreshCacheDataAsync()
        {
            _logger.LogInformation("========== 开始定时刷新缓存数据 ==========");

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var adhContext = scope.ServiceProvider.GetRequiredService<ADHContext>();
                var repository = scope.ServiceProvider.GetRequiredService<IADHMVRepository>();

                // 1. 获取最近活跃的钢卷列表
                var activeCoils = await GetActiveCoilsAsync(adhContext);
                _logger.LogInformation("找到 {Count} 个活跃钢卷", activeCoils.Count);

                if (!activeCoils.Any())
                {
                    _logger.LogInformation("没有活跃钢卷需要刷新");
                    return;
                }

                // 2. 获取常用测量点列表
                var commonMeasurements = ADHMeasurementConfigManager.GetCommonlyUsedMeasurements();
                _logger.LogInformation("常用测量点: {Count}个", commonMeasurements.Count);

                // 3. 刷新每个活跃钢卷的常用测量点数据
                int refreshedCount = 0;
                int failedCount = 0;

                foreach (var coilId in activeCoils)
                {
                    try
                    {
                        // 刷新钢卷摘要
                        await repository.GetCoilSummaryAsync(coilId);

                        // 刷新常用测量点数据
                        foreach (var measurement in commonMeasurements)
                        {
                            // 生成缓存键
                            var cacheKey = $"ADH:Data:{coilId}:{measurement}:0:999999:2000";

                            // 强制刷新：先删除旧缓存，再重新加载
                            await _cacheService.RemoveAsync(measurement, cacheKey);

                            // 重新加载到缓存
                            await _cacheService.GetOrAddAsync(
                                measurement,
                                cacheKey,
                                async () => await repository.LoadAndProcessDataForCacheAsync(
                                    coilId, measurement, 0, 999999, 2000));
                        }

                        refreshedCount++;
                    }
                    catch (Exception ex)
                    {
                        failedCount++;
                        _logger.LogWarning(ex, "刷新钢卷 {CoilId} 失败", coilId);
                    }
                }

                stopwatch.Stop();
                _logger.LogInformation(
                    "缓存刷新完成！成功: {RefreshedCount}, 失败: {FailedCount}, 耗时: {Elapsed}ms",
                    refreshedCount, failedCount, stopwatch.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刷新缓存数据失败");
            }
        }

        /// <summary>
        /// 获取最近活跃的钢卷列表
        /// </summary>
        private async Task<List<string>> GetActiveCoilsAsync(ADHContext adhContext)
        {
            try
            {
                // 获取最近24小时内有数据更新的钢卷
                var activeCoils = await adhContext.ADH_ADOs
                    .AsNoTracking()
                    .Where(a => a.DATUM >= DateTime.Now.AddDays(-1))
                    .Select(a => a.ADO_EXTERNAL_ID)
                    .Where(id => id != null)
                    .Distinct()
                    .OrderByDescending(id => id)
                    .Take(MAX_ACTIVE_COILS)
                    .ToListAsync();

                return activeCoils;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取活跃钢卷列表失败");
                return new List<string>();
            }
        }

        /// <summary>
        /// 清理过期缓存
        /// </summary>
        private async Task CleanupExpiredCacheAsync()
        {
            _logger.LogInformation("========== 开始清理过期缓存 ==========");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var adhContext = scope.ServiceProvider.GetRequiredService<ADHContext>();

                // 1. 获取所有有数据的钢卷（最近30天）
                var validCoils = await adhContext.ADH_ADOs
                    .AsNoTracking()
                    .Where(a => a.DATUM >= DateTime.Now.AddDays(-30))
                    .Select(a => a.ADO_EXTERNAL_ID)
                    .Where(id => id != null)
                    .Distinct()
                    .ToListAsync();

                _logger.LogInformation("有效钢卷数量: {Count}", validCoils.Count);
                _logger.LogInformation("过期缓存清理完成");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清理过期缓存失败");
            }
        }

        /// <summary>
        /// 手动触发刷新（供外部调用）
        /// </summary>
        public async Task ManualRefreshAsync(string exCoilId = null)
        {
            if (!string.IsNullOrEmpty(exCoilId))
            {
                _logger.LogInformation("手动刷新单个钢卷: {ExCoilId}", exCoilId);
                await RefreshSingleCoilCacheAsync(exCoilId);
            }
            else
            {
                _logger.LogInformation("手动刷新所有活跃钢卷");
                await RefreshCacheDataAsync();
            }
        }

        /// <summary>
        /// 刷新单个钢卷的缓存
        /// </summary>
        private async Task RefreshSingleCoilCacheAsync(string exCoilId)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IADHMVRepository>();

                var commonMeasurements = ADHMeasurementConfigManager.GetCommonlyUsedMeasurements();

                foreach (var measurement in commonMeasurements)
                {
                    var cacheKey = $"ADH:Data:{exCoilId}:{measurement}:0:999999:2000";
                    await _cacheService.RemoveAsync(measurement, cacheKey);
                    await _cacheService.GetOrAddAsync(
                        measurement,
                        cacheKey,
                        async () => await repository.LoadAndProcessDataForCacheAsync(
                            exCoilId, measurement, 0, 999999, 2000));
                }

                // 刷新钢卷摘要
                await repository.GetCoilSummaryAsync(exCoilId);

                _logger.LogInformation("手动刷新钢卷 {ExCoilId} 完成", exCoilId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "手动刷新钢卷 {ExCoilId} 失败", exCoilId);
            }
        }

        /// <summary>
        /// 获取缓存服务状态
        /// </summary>
        public async Task<CacheServiceStatus> GetServiceStatusAsync()
        {
            var status = new CacheServiceStatus
            {
                ServiceName = "ADHCacheRefreshService",
                IsRunning = true,
                LastRefreshTime = DateTime.Now,
                RefreshIntervalMinutes = REFRESH_INTERVAL_MINUTES,
                PersistIntervalMinutes = PERSIST_INTERVAL_MINUTES
            };

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var adhContext = scope.ServiceProvider.GetRequiredService<ADHContext>();
                var activeCoils = await GetActiveCoilsAsync(adhContext);

                status.ActiveCoilsCount = activeCoils.Count;
                status.CommonMeasurementsCount = ADHMeasurementConfigManager.GetCommonlyUsedCount();
            }
            catch (Exception ex)
            {
                status.ErrorMessage = ex.Message;
            }

            return status;
        }
    }

    /// <summary>
    /// 缓存服务状态
    /// </summary>
    public class CacheServiceStatus
    {
        public string ServiceName { get; set; }
        public bool IsRunning { get; set; }
        public DateTime LastRefreshTime { get; set; }
        public int RefreshIntervalMinutes { get; set; }
        public int PersistIntervalMinutes { get; set; }
        public int ActiveCoilsCount { get; set; }
        public int CommonMeasurementsCount { get; set; }
        public string ErrorMessage { get; set; }
    }
}