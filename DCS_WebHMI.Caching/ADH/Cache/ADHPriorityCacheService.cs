using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Volo.Abp.Caching.StackExchangeRedis;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Cache.ADH
{
    public interface IADHPriorityCacheService : ITransientDependency
    {
        Task<T> GetOrAddAsync<T>(string measurementName, string key, Func<Task<T>> factory);
        Task RemoveAsync(string measurementName, string key);
        Task RemoveByCoilAsync(string exCoilId);
        Task<Dictionary<string, T>> GetBatchAsync<T>(string exCoilId, List<string> measurementNames, Func<string, Task<T>> factory);
        Task RemoveByPatternAsync(string pattern);
        Dictionary<string, int> GetCacheStatistics();
    }

    public class ADHPriorityCacheService : IADHPriorityCacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IDistributedCache _distributedCache;
        private readonly ILogger<ADHPriorityCacheService> _logger;

        private IConnectionMultiplexer _redisConnection;
        private bool _isRedisAvailable = false;

        private static readonly Dictionary<string, DateTime> _cacheHitStats = new();
        private static readonly object _statsLock = new();

        public ADHPriorityCacheService(IMemoryCache memoryCache, IDistributedCache distributedCache, ILogger<ADHPriorityCacheService> logger)
        {
            _memoryCache = memoryCache;
            _distributedCache = distributedCache;
            _logger = logger;
            InitializeRedisConnection();
        }

        private void InitializeRedisConnection()
        {
            try
            {
                if (_distributedCache is AbpRedisCache redisCache)
                {
                    var field = typeof(AbpRedisCache).GetField("_connectionMultiplexer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (field != null)
                    {
                        _redisConnection = field.GetValue(redisCache) as IConnectionMultiplexer;
                        _isRedisAvailable = _redisConnection != null && _redisConnection.IsConnected;
                        if (_isRedisAvailable) _logger.LogInformation("✅ Redis 连接成功，支持模式删除");
                        else _logger.LogWarning("⚠️ Redis 未连接，模式删除受限");
                    }
                }
                else
                {
                    _logger.LogInformation("ℹ️ 当前未使用 Redis，模式删除使用降级方案");
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "⚠️ Redis 初始化失败");
                _isRedisAvailable = false;
            }
        }

        public async Task<T> GetOrAddAsync<T>(string measurementName, string key, Func<Task<T>> factory)
        {
            var priority = ADHMeasurementConfigManager.GetPriority(measurementName);

            if (priority == MeasurementPriority.Archive)
            {
                _logger.LogInformation("ℹ️ 归档数据，不缓存：{Name}", measurementName);
                return await factory();
            }

            var cacheKey = $"{ADHMeasurementConfigManager.GetCacheKeyPrefix(priority)}{key}";
            var expirationSeconds = ADHMeasurementConfigManager.GetCacheExpirationSeconds(priority);

            // ========== L1 内存缓存 ==========
            if (priority is MeasurementPriority.Critical or MeasurementPriority.High)
            {
                if (_memoryCache.TryGetValue(cacheKey, out T cachedValue))
                {
                    RecordCacheHit(measurementName, "L1");
                    _logger.LogInformation("✅ L1 内存命中 | Key={Key}", cacheKey);
                    return cachedValue;
                }
            }

            // ========== L2 Redis 缓存 ==========
            byte[] redisBytes = await _distributedCache.GetAsync(cacheKey);
            if (redisBytes != null)
            {
                try
                {
                    T value = JsonSerializer.Deserialize<T>(redisBytes);
                    if (value != null)
                    {
                        RecordCacheHit(measurementName, "L2");
                        _logger.LogInformation("✅ L2 Redis 命中 | Key={Key}", cacheKey);

                        if (priority is MeasurementPriority.Critical or MeasurementPriority.High)
                        {
                            var memOpt = new MemoryCacheEntryOptions
                            {
                                SlidingExpiration = TimeSpan.FromSeconds(expirationSeconds / 2),
                                Priority = priority == MeasurementPriority.Critical ? CacheItemPriority.High : CacheItemPriority.Normal
                            };
                            _memoryCache.Set(cacheKey, value, memOpt);
                        }
                        return value;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Redis 反序列化失败，删除旧缓存：{Key}", cacheKey);
                    await _distributedCache.RemoveAsync(cacheKey);
                }
            }

            // ========== 缓存未命中 → 查询数据库 ==========
            RecordCacheMiss(measurementName);
            _logger.LogInformation("🔍 缓存未命中，查询库 | Key={Key}", cacheKey);

            T result = await factory();

            // ========== 统计数据条数 ==========
            int dataCount = 0;
            try
            {
                if (result == null)
                {
                    _logger.LogWarning("⚠️ 数据库返回 NULL，不写入缓存 | Key={Key}", cacheKey);
                }
                else if (result is IEnumerable enumerable)
                {
                    dataCount = enumerable.Cast<object>().Count();
                }
                else
                {
                    dataCount = 1;
                }
            }
            catch
            {
                dataCount = 1;
            }

            _logger.LogInformation("📊 数据库返回 {Count} 条 | Key={Key}", dataCount, cacheKey);

            // ========== ✅ 核心修复：只有 >0 条才写入缓存 ==========
            if (result != null && dataCount > 0)
            {
                // 写入 Redis
                var distOpt = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(expirationSeconds)
                };
                byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(result);
                await _distributedCache.SetAsync(cacheKey, bytes, distOpt);

                // 写入内存
                if (priority is MeasurementPriority.Critical or MeasurementPriority.High)
                {
                    var memOpt = new MemoryCacheEntryOptions
                    {
                        SlidingExpiration = TimeSpan.FromSeconds(expirationSeconds / 2)
                    };
                    _memoryCache.Set(cacheKey, result, memOpt);
                }

                _logger.LogInformation("💾 写入缓存成功 | Key={Key} | 条数={Count}", cacheKey, dataCount);
            }
            else
            {
                _logger.LogWarning("⚠️ 数据为空，不写入缓存 | Key={Key}", cacheKey);
            }

            return result;
        }

        public async Task RemoveAsync(string measurementName, string key)
        {
            var priority = ADHMeasurementConfigManager.GetPriority(measurementName);
            var cacheKey = $"{ADHMeasurementConfigManager.GetCacheKeyPrefix(priority)}{key}";
            _memoryCache.Remove(cacheKey);
            await _distributedCache.RemoveAsync(cacheKey);
            _logger.LogInformation("🗑️ 删除缓存 | Key={Key}", cacheKey);
        }

        public async Task RemoveByCoilAsync(string exCoilId)
        {
            _logger.LogInformation("🗑️ 清除钢卷缓存：{ExCoilId}", exCoilId);
            await RemoveByPatternAsync($"ADH:*:{exCoilId}:*");
        }

        public async Task RemoveByPatternAsync(string pattern)
        {
            _logger.LogInformation("🗑️ 按模式删除：{Pattern}", pattern);
            if (_isRedisAvailable && _redisConnection != null)
                await RemoveByPatternWithRedisAsync(pattern);
            else
                await RemoveByPatternWithFallbackAsync(pattern);
        }

        private async Task RemoveByPatternWithRedisAsync(string pattern)
        {
            try
            {
                int deleted = 0;
                foreach (var endpoint in _redisConnection.GetEndPoints())
                {
                    var server = _redisConnection.GetServer(endpoint);
                    var db = _redisConnection.GetDatabase();
                    foreach (var key in server.Keys(pattern: pattern, pageSize: 1000))
                    {
                        await db.KeyDeleteAsync(key);
                        _memoryCache.Remove(key.ToString());
                        deleted++;
                    }
                }
                _logger.LogInformation("🗑️ Redis 删除完成，共 {Count} 条", deleted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Redis 模式删除失败");
            }
        }

        private async Task RemoveByPatternWithFallbackAsync(string pattern)
        {
            _logger.LogWarning("⚠️ Redis 不可用，仅删除内存缓存（降级模式）");
            await Task.CompletedTask;
        }

        public async Task<Dictionary<string, T>> GetBatchAsync<T>(string exCoilId, List<string> measurementNames, Func<string, Task<T>> factory)
        {
            var result = new Dictionary<string, T>();
            var tasks = new List<Task>();

            foreach (var name in measurementNames)
            {
                var key = $"{exCoilId}:{name}";
                tasks.Add(Task.Run(async () =>
                {
                    var val = await GetOrAddAsync(name, key, () => factory(name));
                    lock (result) result[name] = val;
                }));
            }

            await Task.WhenAll(tasks);
            return result;
        }

        private void RecordCacheHit(string measurementName, string level)
        {
            lock (_statsLock) _cacheHitStats[$"{measurementName}_{level}"] = DateTime.Now;
        }

        private void RecordCacheMiss(string measurementName)
        {
            lock (_statsLock) _cacheHitStats[$"{measurementName}_Miss"] = DateTime.Now;
        }

        public Dictionary<string, int> GetCacheStatistics()
        {
            lock (_statsLock)
                return _cacheHitStats.GroupBy(kv => kv.Key.Split('_')[0]).ToDictionary(g => g.Key, g => g.Count());
        }
    }
}