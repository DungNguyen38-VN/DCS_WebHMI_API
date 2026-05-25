// DCS_WebHMI.Caching/ADH/Cache/CacheAccessStatistics.cs
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace DCS_WebHMI.Cache.ADH
{
    /// <summary>
    /// 缓存访问统计数据
    /// </summary>
    public class CacheAccessRecord
    {
        public string CacheKey { get; set; }
        public string MeasurementName { get; set; }
        public string ExCoilId { get; set; }
        public DateTime LastAccessTime { get; set; }
        public long AccessCount { get; set; }
        public double AverageQueryDurationMs { get; set; }
        public DateTime DataTimestamp { get; set; }
    }

    /// <summary>
    /// 缓存冷热状态
    /// </summary>
    public enum CacheHeatStatus
    {
        Hot,    // 热数据 - L1内存缓存
        Warm,   // 温数据 - L2 Redis缓存
        Cold,   // 冷数据 - 数据库查询
        Frozen  // 冻结数据 - 归档，不缓存
    }

    /// <summary>
    /// 缓存访问统计服务接口
    /// </summary>
    public interface ICacheAccessStatisticsService
    {
        Task RecordAccessAsync(string cacheKey, string measurementName, string exCoilId, double queryDurationMs);
        Task<CacheHeatStatus> GetHeatStatusAsync(string measurementName, string exCoilId, DateTime dataTimestamp);
        Task<Dictionary<string, double>> GetAccessFrequencyAsync(int topN = 100);
        Task UpdateHeatStatusAsync();
        Task CleanupOldStatisticsAsync(int daysToKeep = 30);
    }

    /// <summary>
    /// 缓存访问统计服务实现
    /// </summary>
    public class CacheAccessStatisticsService : ICacheAccessStatisticsService, IDisposable
    {
        private readonly ILogger<CacheAccessStatisticsService> _logger;
        private readonly IConnectionMultiplexer _redisConnection;
        private readonly IDatabase _redisDb;
        private bool _redisAvailable;

        // 内存中的统计（高频写入，定期刷到Redis）
        private static readonly ConcurrentDictionary<string, CacheAccessRecord> _accessStats = new();
        private static readonly SemaphoreSlim _flushLock = new(1, 1);
        private readonly TimeSpan _flushInterval = TimeSpan.FromMinutes(5);
        private readonly Timer _flushTimer;

        // 配置参数
        private const int HOT_ACCESS_THRESHOLD = 100;      // 热数据：最近7天访问超过100次
        private const int WARM_ACCESS_THRESHOLD = 20;      // 温数据：最近7天访问超过20次
        private const int HOT_DAYS = 7;                    // 热数据保留天数
        private const int WARM_DAYS = 14;                  // 温数据保留天数

        public CacheAccessStatisticsService(ILogger<CacheAccessStatisticsService> logger)
        {
            _logger = logger;

            // 尝试连接Redis
            try
            {
                // 从配置文件读取连接字符串更合适，这里先使用默认，实际应从 IConfiguration 获取
                var redisConfig = "localhost:6379,abortConnect=false";
                _redisConnection = ConnectionMultiplexer.Connect(redisConfig);
                _redisDb = _redisConnection.GetDatabase();
                _redisAvailable = _redisConnection.IsConnected;
                if (_redisAvailable)
                    _logger.LogInformation("Redis连接成功，缓存统计将持久化到Redis");
                else
                    _logger.LogWarning("Redis连接失败，统计将仅在内存中保存");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis连接失败，统计将仅在内存中保存");
                _redisAvailable = false;
                _redisDb = null;
                _redisConnection = null;
            }

            // 启动定时刷盘
            _flushTimer = new Timer(async _ => await FlushToRedisAsync(), null, _flushInterval, _flushInterval);
        }

        /// <summary>
        /// 记录缓存访问
        /// </summary>
        public async Task RecordAccessAsync(string cacheKey, string measurementName, string exCoilId, double queryDurationMs)
        {
            var key = $"{measurementName}:{exCoilId}";

            var record = _accessStats.GetOrAdd(key, new CacheAccessRecord
            {
                CacheKey = cacheKey,
                MeasurementName = measurementName,
                ExCoilId = exCoilId,
                LastAccessTime = DateTime.Now,
                AccessCount = 0,
                AverageQueryDurationMs = 0
            });

            // 更新统计（线程安全）
            lock (record)
            {
                record.AccessCount++;
                record.LastAccessTime = DateTime.Now;
                record.AverageQueryDurationMs = (record.AverageQueryDurationMs * (record.AccessCount - 1) + queryDurationMs) / record.AccessCount;
            }

            // 每1000次访问触发一次刷盘（异步，不等待）
            if (record.AccessCount % 1000 == 0)
            {
                _ = Task.Run(async () => await FlushToRedisAsync());
            }

            await Task.CompletedTask;
        }

        /// <summary>
        /// 获取缓存的热度状态
        /// </summary>
        public async Task<CacheHeatStatus> GetHeatStatusAsync(string measurementName, string exCoilId, DateTime dataTimestamp)
        {
            var key = $"{measurementName}:{exCoilId}";
            var age = (DateTime.Now - dataTimestamp).Days;

            // 1. 冻结数据：超过30天，直接查库
            if (age > 30)
            {
                return CacheHeatStatus.Frozen;
            }

            // 2. 冷数据：超过14天，查数据库
            if (age > WARM_DAYS)
            {
                return CacheHeatStatus.Cold;
            }

            // 3. 获取访问统计
            CacheAccessRecord record = null;
            if (_accessStats.TryGetValue(key, out var memRecord))
            {
                record = memRecord;
            }
            else if (_redisAvailable && _redisDb != null)
            {
                var redisValue = await _redisDb.StringGetAsync($"cache:stat:{key}");
                if (redisValue.HasValue)
                {
                    // 修复歧义：显式转换为 string
                    var jsonString = redisValue.ToString();
                    record = JsonSerializer.Deserialize<CacheAccessRecord>(jsonString);
                }
            }

            // 4. 根据访问频率判断
            if (record != null)
            {
                var recentAccessCount = record.AccessCount;

                // 热数据：访问频繁 且 数据较新
                if (recentAccessCount >= HOT_ACCESS_THRESHOLD && age <= HOT_DAYS)
                {
                    return CacheHeatStatus.Hot;
                }

                // 温数据：有一定访问量
                if (recentAccessCount >= WARM_ACCESS_THRESHOLD && age <= WARM_DAYS)
                {
                    return CacheHeatStatus.Warm;
                }
            }

            // 5. 默认：根据数据年龄判断
            if (age <= HOT_DAYS)
                return CacheHeatStatus.Hot;
            if (age <= WARM_DAYS)
                return CacheHeatStatus.Warm;

            return CacheHeatStatus.Cold;
        }

        /// <summary>
        /// 获取访问频率最高的数据
        /// </summary>
        public async Task<Dictionary<string, double>> GetAccessFrequencyAsync(int topN = 100)
        {
            await FlushToRedisAsync(); // 先同步最新数据

            var result = new Dictionary<string, double>();

            if (_redisAvailable && _redisDb != null && _redisConnection != null)
            {
                try
                {
                    var endpoints = _redisConnection.GetEndPoints();
                    if (endpoints.Length == 0)
                        return result;

                    var server = _redisConnection.GetServer(endpoints.First());
                    var keys = server.Keys(pattern: "cache:stat:*");

                    var stats = new List<(string Key, double Frequency)>();

                    foreach (var key in keys)
                    {
                        var value = await _redisDb.StringGetAsync(key);
                        if (value.HasValue)
                        {
                            var jsonString = value.ToString();
                            var record = JsonSerializer.Deserialize<CacheAccessRecord>(jsonString);
                            if (record != null)
                            {
                                var days = Math.Max(1, (DateTime.Now - record.LastAccessTime).TotalDays);
                                var frequency = record.AccessCount / days;
                                stats.Add((record.MeasurementName, frequency));
                            }
                        }
                    }

                    foreach (var stat in stats.OrderByDescending(x => x.Frequency).Take(topN))
                    {
                        result[stat.Key] = stat.Frequency;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "获取访问频率统计数据失败");
                }
            }
            else
            {
                // 从内存获取
                foreach (var kv in _accessStats.OrderByDescending(x => x.Value.AccessCount).Take(topN))
                {
                    result[kv.Key] = kv.Value.AccessCount;
                }
            }

            return result;
        }

        /// <summary>
        /// 更新缓存热度状态（定时任务调用）
        /// </summary>
        public async Task UpdateHeatStatusAsync()
        {
            _logger.LogInformation("开始更新缓存热度状态...");

            await FlushToRedisAsync();

            if (!_redisAvailable || _redisDb == null || _redisConnection == null)
            {
                _logger.LogWarning("Redis不可用，跳过热度状态更新");
                return;
            }

            try
            {
                var endpoints = _redisConnection.GetEndPoints();
                if (endpoints.Length == 0) return;

                var server = _redisConnection.GetServer(endpoints.First());
                var keys = server.Keys(pattern: "ADH:*");

                int removedCount = 0;
                foreach (var key in keys)
                {
                    var keyStr = key.ToString();
                    // 解析key获取钢卷ID和测量点（根据实际缓存键格式调整）
                    // 示例格式: ADH:Critical:COIL123:THICKNESS 或 ADH:High:COIL123:TEMP
                    var parts = keyStr.Split(':');
                    if (parts.Length >= 3)
                    {
                        var priorityPrefix = parts[1]; // Critical, High, Normal, Low
                        var exCoilId = parts[2];
                        var measurementName = parts.Length > 3 ? parts[3] : "Unknown";

                        // 注意：这里无法直接从缓存键获取数据时间戳，需要从业务数据中获取
                        // 简化处理：根据前缀判断是否可能是冷数据
                        if (priorityPrefix == "Critical" || priorityPrefix == "High")
                        {
                            // 假设数据时间戳为当前时间减去10天（示例，实际应查询真实时间戳）
                            var mockDataTimestamp = DateTime.Now.AddDays(-10);
                            var heatStatus = await GetHeatStatusAsync(measurementName, exCoilId, mockDataTimestamp);
                            if (heatStatus == CacheHeatStatus.Cold || heatStatus == CacheHeatStatus.Frozen)
                            {
                                await _redisDb.KeyDeleteAsync(key);
                                removedCount++;
                                _logger.LogDebug("移除冷数据缓存: {Key}", keyStr);
                            }
                        }
                    }
                }

                _logger.LogInformation("缓存热度更新完成，移除了 {Count} 个冷数据缓存", removedCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新缓存热度状态失败");
            }
        }

        /// <summary>
        /// 清理过期统计数据
        /// </summary>
        public async Task CleanupOldStatisticsAsync(int daysToKeep = 30)
        {
            _logger.LogInformation("清理过期统计数据，保留 {Days} 天", daysToKeep);

            var cutoffTime = DateTime.Now.AddDays(-daysToKeep);

            // 清理内存中的过期记录
            var expiredKeys = _accessStats
                .Where(kv => kv.Value.LastAccessTime < cutoffTime)
                .Select(kv => kv.Key)
                .ToList();

            foreach (var key in expiredKeys)
            {
                _accessStats.TryRemove(key, out _);
            }

            // 清理Redis中的过期记录
            if (_redisAvailable && _redisDb != null && _redisConnection != null)
            {
                try
                {
                    var endpoints = _redisConnection.GetEndPoints();
                    if (endpoints.Length > 0)
                    {
                        var server = _redisConnection.GetServer(endpoints.First());
                        var keys = server.Keys(pattern: "cache:stat:*");

                        foreach (var key in keys)
                        {
                            var value = await _redisDb.StringGetAsync(key);
                            if (value.HasValue)
                            {
                                var jsonString = value.ToString();
                                var record = JsonSerializer.Deserialize<CacheAccessRecord>(jsonString);
                                if (record != null && record.LastAccessTime < cutoffTime)
                                {
                                    await _redisDb.KeyDeleteAsync(key);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "清理Redis过期统计失败");
                }
            }

            _logger.LogInformation("清理完成，移除了 {Count} 个过期统计", expiredKeys.Count);
        }

        /// <summary>
        /// 将内存统计刷到Redis
        /// </summary>
        private async Task FlushToRedisAsync()
        {
            if (!_redisAvailable || _redisDb == null)
                return;

            if (await _flushLock.WaitAsync(0) == false)
                return;

            try
            {
                // 创建快照，避免迭代时被修改
                var toFlush = _accessStats.ToArray();
                foreach (var kv in toFlush)
                {
                    var key = $"cache:stat:{kv.Key}";
                    var json = JsonSerializer.Serialize(kv.Value);
                    await _redisDb.StringSetAsync(key, json, TimeSpan.FromDays(30));
                }

                if (toFlush.Length > 0)
                    _logger.LogDebug("刷盘完成，共 {Count} 条统计", toFlush.Length);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刷盘失败");
            }
            finally
            {
                _flushLock.Release();
            }
        }

        public void Dispose()
        {
            _flushTimer?.Dispose();
            _flushLock?.Dispose();
            _redisConnection?.Dispose();
        }
    }
}