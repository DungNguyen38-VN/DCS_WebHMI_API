// DCS_WebHMI.Domain/ADH/Cache/ICachePersistenceService.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Cache.ADH
{
    /// <summary>
    /// 缓存持久化服务接口
    /// </summary>
    public interface ICachePersistenceService : ITransientDependency
    {
        /// <summary>
        /// 保存缓存到磁盘（关闭时调用）
        /// </summary>
        Task PersistCacheOnShutdownAsync();

        /// <summary>
        /// 定时保存缓存
        /// </summary>
        Task PersistCachePeriodicallyAsync();

        /// <summary>
        /// 从磁盘恢复缓存
        /// </summary>
        Task<bool> RestoreCacheAsync();

        /// <summary>
        /// 获取缓存大小信息
        /// </summary>
        Task<CacheSizeInfo> GetCacheSizeInfoAsync();
    }

    /// <summary>
    /// 缓存持久化服务实现
    /// </summary>
    public class CachePersistenceService : ICachePersistenceService
    {
        private readonly IDistributedCache _distributedCache;
        private readonly ILogger<CachePersistenceService> _logger;
        private readonly string _cacheBackupPath;
        private readonly string _shutdownBackupFile;
        private readonly string _periodicBackupFile;

        // 需要持久化的缓存键前缀（优先级高的数据）
        private readonly string[] _persistentKeyPrefixes = new[]
        {
            "ADH:Critical:",
            "ADH:High:",
            "ADH:Config:",
            "ADH:Metadata:",
            "ADH:Coil:Summary:"
        };

        // Redis 连接（用于枚举所有键）
        private IConnectionMultiplexer _redisConnection;

        // 保存状态
        private static int _isPersisting = 0;
        private DateTime _lastPersistedTime = DateTime.MinValue;

        public CachePersistenceService(
            IDistributedCache distributedCache,
            ILogger<CachePersistenceService> logger)
        {
            _distributedCache = distributedCache;
            _logger = logger;

            // 创建备份目录
            _cacheBackupPath = Path.Combine(AppContext.BaseDirectory, "CacheBackups");
            if (!Directory.Exists(_cacheBackupPath))
                Directory.CreateDirectory(_cacheBackupPath);

            _shutdownBackupFile = Path.Combine(_cacheBackupPath, "shutdown_cache.dat");
            _periodicBackupFile = Path.Combine(_cacheBackupPath, "periodic_cache.dat");
            _logger.LogInformation("==================================================");
            _logger.LogInformation("📂 缓存备份根目录: {CacheBackupPath}", _cacheBackupPath);
            _logger.LogInformation("💾 服务关闭时保存到: {ShutdownFile}", _shutdownBackupFile);
            _logger.LogInformation("⏱️ 定时备份保存到: {PeriodicFile}", _periodicBackupFile);
            _logger.LogInformation("==================================================");

            // 尝试获取 Redis 连接
            TryGetRedisConnection();
        }

        /// <summary>
        /// 系统关闭时保存缓存（同步版本，确保在关闭前完成）
        /// </summary>
        public async Task PersistCacheOnShutdownAsync()
        {
            // 防止重复保存
            if (Interlocked.Exchange(ref _isPersisting, 1) == 1)
            {
                _logger.LogWarning("缓存正在保存中，跳过本次保存");
                return;
            }

            try
            {
                _logger.LogWarning("========== 开始保存缓存（系统关闭） ==========");
                _logger.LogWarning("保存时间: {Time}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));

                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                // 1. 获取所有需要保存的缓存键值对
                var cacheEntries = await GetAllCacheEntriesAsync();

                if (cacheEntries.Count == 0)
                {
                    _logger.LogWarning("没有需要保存的缓存数据");
                    return;
                }

                // 2. 保存到临时文件（先写临时文件，再重命名，避免写入过程中断导致文件损坏）
                var tempFile = _shutdownBackupFile + ".tmp";

                await using (var fileStream = File.Create(tempFile))
                await using (var gzipStream = new GZipStream(fileStream, CompressionLevel.Optimal))
                {
                    var options = new JsonSerializerOptions
                    {
                        WriteIndented = false  // 节省空间
                    };
                    await JsonSerializer.SerializeAsync(gzipStream, cacheEntries, options);
                }

                // 3. 替换正式文件
                if (File.Exists(_shutdownBackupFile))
                    File.Replace(tempFile, _shutdownBackupFile, null);
                else
                    File.Move(tempFile, _shutdownBackupFile);

                stopwatch.Stop();

                _logger.LogWarning("缓存保存完成！共保存 {Count} 个条目，大小: {Size:F2} MB，耗时: {Elapsed}ms",
                    cacheEntries.Count,
                    new FileInfo(_shutdownBackupFile).Length / 1024.0 / 1024.0,
                    stopwatch.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "系统关闭时保存缓存失败");
            }
            finally
            {
                Interlocked.Exchange(ref _isPersisting, 0);
            }
        }

        /// <summary>
        /// 定时保存缓存
        /// </summary>
        public async Task PersistCachePeriodicallyAsync()
        {
            if (Interlocked.Exchange(ref _isPersisting, 1) == 1)
            {
                _logger.LogDebug("缓存正在保存中，跳过本次定时保存");
                return;
            }

            try
            {
                var cacheEntries = await GetAllCacheEntriesAsync();

                if (cacheEntries.Count == 0)
                    return;

                // 保存到定时备份文件
                var tempFile = _periodicBackupFile + ".tmp";

                await using (var fileStream = File.Create(tempFile))
                await using (var gzipStream = new GZipStream(fileStream, CompressionLevel.Optimal))
                {
                    await JsonSerializer.SerializeAsync(gzipStream, cacheEntries);
                }

                if (File.Exists(_periodicBackupFile))
                    File.Replace(tempFile, _periodicBackupFile, null);
                else
                    File.Move(tempFile, _periodicBackupFile);

                _lastPersistedTime = DateTime.Now;

                _logger.LogDebug("定时缓存保存完成，共 {Count} 个条目", cacheEntries.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "定时保存缓存失败");
            }
            finally
            {
                Interlocked.Exchange(ref _isPersisting, 0);
            }
        }

        /// <summary>
        /// 从磁盘恢复缓存
        /// </summary>
        public async Task<bool> RestoreCacheAsync()
        {
            _logger.LogInformation("尝试从磁盘恢复缓存...");

            // 优先使用关闭时保存的缓存
            string backupFile = null;
            if (File.Exists(_shutdownBackupFile))
            {
                backupFile = _shutdownBackupFile;
                _logger.LogInformation("找到关闭时保存的缓存文件");
            }
            else if (File.Exists(_periodicBackupFile))
            {
                backupFile = _periodicBackupFile;
                _logger.LogInformation("找到定时保存的缓存文件");
            }

            if (backupFile == null)
            {
                _logger.LogInformation("未找到缓存备份文件");
                return false;
            }

            try
            {
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                // 读取并解压
                await using var fileStream = File.OpenRead(backupFile);
                await using var gzipStream = new GZipStream(fileStream, CompressionMode.Decompress);

                var cacheEntries = await JsonSerializer.DeserializeAsync<Dictionary<string, byte[]>>(gzipStream);

                if (cacheEntries == null || cacheEntries.Count == 0)
                {
                    _logger.LogWarning("缓存备份文件为空");
                    return false;
                }

                // 恢复到 Redis（批量操作）
                var restoreTasks = cacheEntries.Select(async entry =>
                {
                    try
                    {
                        await _distributedCache.SetAsync(entry.Key, entry.Value);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "恢复缓存键失败: {Key}", entry.Key);
                    }
                });

                await Task.WhenAll(restoreTasks);

                stopwatch.Stop();

                _logger.LogInformation("缓存恢复完成！共恢复 {Count} 个条目，耗时: {Elapsed}ms",
                    cacheEntries.Count, stopwatch.ElapsedMilliseconds);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "恢复缓存失败");
                return false;
            }
        }

        /// <summary>
        /// 获取缓存大小信息
        /// </summary>
        public async Task<CacheSizeInfo> GetCacheSizeInfoAsync()
        {
            var info = new CacheSizeInfo();

            // 获取备份文件信息
            if (File.Exists(_shutdownBackupFile))
            {
                var fileInfo = new FileInfo(_shutdownBackupFile);
                info.ShutdownBackupSizeMB = fileInfo.Length / 1024.0 / 1024.0;
                info.LastShutdownBackupTime = fileInfo.LastWriteTime;
            }

            if (File.Exists(_periodicBackupFile))
            {
                var fileInfo = new FileInfo(_periodicBackupFile);
                info.PeriodicBackupSizeMB = fileInfo.Length / 1024.0 / 1024.0;
                info.LastPeriodicBackupTime = fileInfo.LastWriteTime;
            }

            info.LastPersistedTime = _lastPersistedTime;

            // 获取 Redis 中的缓存数量（如果可用）
            if (_redisConnection != null && _redisConnection.IsConnected)
            {
                try
                {
                    var server = _redisConnection.GetServer(_redisConnection.GetEndPoints().First());
                    info.RedisKeyCount = server.Keys(pattern: "ADH:*").Count();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "获取 Redis 键数量失败");
                }
            }

            return info;
        }

        #region 私有方法

        /// <summary>
        /// 获取所有需要保存的缓存条目
        /// </summary>
        private async Task<Dictionary<string, byte[]>> GetAllCacheEntriesAsync()
        {
            var entries = new Dictionary<string, byte[]>();

            if (_redisConnection != null && _redisConnection.IsConnected)
            {
                // 从 Redis 获取所有匹配的键
                await GetRedisCacheEntriesAsync(entries);
            }
            else
            {
                // 降级方案：只保存已知的缓存键
                await GetKnownCacheEntriesAsync(entries);
            }

            return entries;
        }

        /// <summary>
        /// 从 Redis 获取缓存条目
        /// </summary>
        private async Task GetRedisCacheEntriesAsync(Dictionary<string, byte[]> entries)
        {
            try
            {
                var db = _redisConnection.GetDatabase();
                var endpoints = _redisConnection.GetEndPoints();

                foreach (var endpoint in endpoints)
                {
                    var server = _redisConnection.GetServer(endpoint);

                    // 使用 SCAN 命令遍历所有 ADH 相关的键
                    var keys = server.Keys(pattern: "ADH:*", pageSize: 100);

                    foreach (var key in keys)
                    {
                        var keyStr = key.ToString();

                        // 只保存高优先级的缓存
                        if (ShouldPersistKey(keyStr))
                        {
                            var value = await db.StringGetAsync(key);
                            if (value.HasValue)
                            {
                                entries[keyStr] = value;
                            }
                        }
                    }
                }

                _logger.LogInformation("从 Redis 获取到 {Count} 个缓存条目", entries.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "从 Redis 获取缓存失败");
            }
        }

        /// <summary>
        /// 获取已知的缓存条目（降级方案）
        /// </summary>
        private async Task GetKnownCacheEntriesAsync(Dictionary<string, byte[]> entries)
        {
            // 这里可以维护一个活跃缓存键的列表
            // 简化实现：只保存元数据类缓存
            var knownKeys = new[]
            {
                "ADH:Metadata:AllPositions",
                "ADH:Metadata:PositionMeasurements:all",
                "ADH:Metadata:PositionMeasurements:mill",
                "ADH:Metadata:PositionMeasurements:coiler"
            };

            foreach (var key in knownKeys)
            {
                try
                {
                    var value = await _distributedCache.GetAsync(key);
                    if (value != null)
                    {
                        entries[key] = value;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "获取已知缓存失败: {Key}", key);
                }
            }
        }

        /// <summary>
        /// 判断是否应该持久化该键
        /// </summary>
        private bool ShouldPersistKey(string key)
        {
            return _persistentKeyPrefixes.Any(prefix => key.StartsWith(prefix));
        }

        /// <summary>
        /// 尝试获取 Redis 连接
        /// </summary>
        private void TryGetRedisConnection()
        {
            try
            {
                // 从配置中获取 Redis 连接字符串
                var redisConfig = "localhost:6379"; // 应从配置文件读取
                _redisConnection = ConnectionMultiplexer.Connect(redisConfig);
                _logger.LogInformation("Redis 连接成功，可以枚举所有缓存键");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "无法连接 Redis，将使用降级方案保存缓存");
                _redisConnection = null;
            }
        }

        #endregion
    }

    /// <summary>
    /// 缓存大小信息
    /// </summary>
    public class CacheSizeInfo
    {
        public double ShutdownBackupSizeMB { get; set; }
        public double PeriodicBackupSizeMB { get; set; }
        public DateTime LastShutdownBackupTime { get; set; }
        public DateTime LastPeriodicBackupTime { get; set; }
        public DateTime LastPersistedTime { get; set; }
        public long RedisKeyCount { get; set; }
    }
}