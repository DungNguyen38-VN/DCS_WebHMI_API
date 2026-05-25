// DCS_WebHMI.Cache.ADH/AdaptivePriorityCacheService.cs
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Cache.ADH
{
    /// <summary>
    /// 自适应优先级缓存服务 - 支持动态冷热分层
    /// </summary>
    public interface IAdaptiveCacheService : ITransientDependency
    {
        Task<T> GetOrAddAsync<T>(string exCoilId, string measurementName, DateTime dataTimestamp,
            Func<Task<T>> factory, int maxHotPoints = 2000);
        Task<T> GetOrAddWithHeatAwareAsync<T>(string exCoilId, string measurementName, DateTime dataTimestamp,
            Func<Task<T>> factory, int targetPoints = 2000);
    }

    public class AdaptivePriorityCacheService : IAdaptiveCacheService
    {
        private readonly IMemoryCache _l1Cache;
        private readonly IDistributedCache _l2Cache;
        private readonly ICacheAccessStatisticsService _statisticsService;
        private readonly ILogger<AdaptivePriorityCacheService> _logger;

        // 热数据点数限制（最多存储2000个测量点）
        private const int MAX_HOT_POINTS = 2000;
        private static readonly ConcurrentDictionary<string, int> _hotPointCount = new();

        public AdaptivePriorityCacheService(
            IMemoryCache memoryCache,
            IDistributedCache distributedCache,
            ICacheAccessStatisticsService statisticsService,
            ILogger<AdaptivePriorityCacheService> logger)
        {
            _l1Cache = memoryCache;
            _l2Cache = distributedCache;
            _statisticsService = statisticsService;
            _logger = logger;
        }

        /// <summary>
        /// 智能获取数据（自动处理冷热分层）
        /// </summary>
        public async Task<T> GetOrAddAsync<T>(string exCoilId, string measurementName, DateTime dataTimestamp,
            Func<Task<T>> factory, int maxHotPoints = 2000)
        {
            var stopwatch = Stopwatch.StartNew();
            var cacheKey = GenerateCacheKey(exCoilId, measurementName);

            try
            {
                // 1. 获取数据的热度状态
                var heatStatus = await _statisticsService.GetHeatStatusAsync(measurementName, exCoilId, dataTimestamp);

                _logger.LogDebug("缓存状态判断: {ExCoilId}/{MeasurementName} -> {HeatStatus}, 数据年龄: {Age}天",
                    exCoilId, measurementName, heatStatus, (DateTime.Now - dataTimestamp).Days);

                switch (heatStatus)
                {
                    case CacheHeatStatus.Hot:
                        // 热数据：L1内存缓存
                        return await GetFromL1OrFactoryAsync(cacheKey, factory, heatStatus);

                    case CacheHeatStatus.Warm:
                        // 温数据：L2 Redis缓存
                        return await GetFromL2OrFactoryAsync(cacheKey, factory, heatStatus);

                    case CacheHeatStatus.Cold:
                        // 冷数据：直接查库，不缓存
                        _logger.LogInformation("冷数据，直接查询数据库: {CacheKey}", cacheKey);
                        return await factory();

                    case CacheHeatStatus.Frozen:
                        // 冻结数据：查库，不缓存
                        _logger.LogInformation("冻结数据，直接查询数据库: {CacheKey}", cacheKey);
                        return await factory();

                    default:
                        return await GetFromL2OrFactoryAsync(cacheKey, factory, heatStatus);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "自适应缓存获取失败，降级到直接查询: {CacheKey}", cacheKey);
                return await factory();
            }
            finally
            {
                stopwatch.Stop();
                // 记录访问统计（异步，不阻塞）
                _ = _statisticsService.RecordAccessAsync(cacheKey, measurementName, exCoilId, stopwatch.ElapsedMilliseconds);
            }
        }

        /// <summary>
        /// 带点数限制的智能获取（热数据最多存储2000个测量点）
        /// </summary>
        public async Task<T> GetOrAddWithHeatAwareAsync<T>(string exCoilId, string measurementName, DateTime dataTimestamp,
            Func<Task<T>> factory, int targetPoints = 2000)
        {
            var key = $"{exCoilId}:{measurementName}";

            // 检查热数据点数限制
            if (_hotPointCount.TryGetValue(exCoilId, out var currentCount) && currentCount >= MAX_HOT_POINTS)
            {
                _logger.LogDebug("钢卷 {ExCoilId} 的热数据点数已达上限 {MaxPoints}，自动降级为温数据",
                    exCoilId, MAX_HOT_POINTS);

                // 超过限制，直接使用温数据策略
                var cacheKey = GenerateCacheKey(exCoilId, measurementName);
                return await GetFromL2OrFactoryAsync(cacheKey, factory, CacheHeatStatus.Warm);
            }

            // 正常获取
            var result = await GetOrAddAsync(exCoilId, measurementName, dataTimestamp, factory, targetPoints);

            // 如果成功获取且是热数据，增加计数
            if (result != null)
            {
                _hotPointCount.AddOrUpdate(exCoilId, 1, (_, count) => count + 1);
            }

            return result;
        }

        #region 私有方法

        private async Task<T> GetFromL1OrFactoryAsync<T>(string cacheKey, Func<Task<T>> factory, CacheHeatStatus status)
        {
            // L1: 内存缓存
            if (_l1Cache.TryGetValue(cacheKey, out T value))
            {
                _logger.LogDebug("L1缓存命中: {CacheKey}", cacheKey);
                return value;
            }

            // L2: Redis缓存
            var cachedBytes = await _l2Cache.GetAsync(cacheKey);
            if (cachedBytes != null)
            {
                try
                {
                    value = System.Text.Json.JsonSerializer.Deserialize<T>(cachedBytes);
                    if (value != null)
                    {
                        _logger.LogDebug("L2缓存命中，回填L1: {CacheKey}", cacheKey);

                        // 回填L1缓存
                        _l1Cache.Set(cacheKey, value, new MemoryCacheEntryOptions
                        {
                            SlidingExpiration = TimeSpan.FromMinutes(5),  // 热数据5分钟滑动过期
                            Priority = CacheItemPriority.High
                        });

                        return value;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "L2缓存反序列化失败: {CacheKey}", cacheKey);
                    await _l2Cache.RemoveAsync(cacheKey);
                }
            }

            // 数据库查询
            _logger.LogInformation("缓存未命中，查询数据库: {CacheKey}", cacheKey);
            value = await factory();

            if (value != null)
            {
                // 写入L2（Redis）
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(7)  // 温数据保留7天
                };
                var bytes = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(value);
                await _l2Cache.SetAsync(cacheKey, bytes, options);

                // 热数据写入L1
                if (status == CacheHeatStatus.Hot)
                {
                    _l1Cache.Set(cacheKey, value, new MemoryCacheEntryOptions
                    {
                        SlidingExpiration = TimeSpan.FromMinutes(5),
                        Priority = CacheItemPriority.High
                    });
                }
            }

            return value;
        }

        private async Task<T> GetFromL2OrFactoryAsync<T>(string cacheKey, Func<Task<T>> factory, CacheHeatStatus status)
        {
            // L2: Redis缓存
            var cachedBytes = await _l2Cache.GetAsync(cacheKey);
            if (cachedBytes != null)
            {
                try
                {
                    var value = System.Text.Json.JsonSerializer.Deserialize<T>(cachedBytes);
                    if (value != null)
                    {
                        _logger.LogDebug("L2缓存命中: {CacheKey}", cacheKey);
                        return value;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "L2缓存反序列化失败: {CacheKey}", cacheKey);
                    await _l2Cache.RemoveAsync(cacheKey);
                }
            }

            // 数据库查询
            _logger.LogInformation("缓存未命中，查询数据库: {CacheKey}", cacheKey);
            var result = await factory();

            if (result != null)
            {
                var expiration = status == CacheHeatStatus.Warm
                    ? TimeSpan.FromDays(7)   // 温数据7天
                    : TimeSpan.FromDays(1);   // 其他1天

                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration
                };
                var bytes = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(result);
                await _l2Cache.SetAsync(cacheKey, bytes, options);
            }

            return result;
        }

        private string GenerateCacheKey(string exCoilId, string measurementName)
        {
            return $"ADH:Adaptive:{exCoilId}:{measurementName}";
        }

        #endregion
    }
}