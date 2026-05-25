using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Caching.StackExchangeRedis;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Cache.ADH
{
    public interface IADHCacheService : ITransientDependency
    {
        Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, DistributedCacheEntryOptions options = null);
        Task RemoveAsync(string key);
        Task RemoveByPatternAsync(string pattern);
        Task RemoveByPatternWithLuaAsync(string pattern);
        Task<int> RemoveByPatternBatchAsync(string pattern, int batchSize = 100);
    }

    public class ADHCacheService : IADHCacheService
    {
        private readonly IDistributedCache _distributedCache;
        private readonly ADHCacheOptions _cacheOptions;
        private readonly ILogger<ADHCacheService> _logger; // 👈 注入日志

        // 👈 构造函数加入 ILogger
        public ADHCacheService(
            IDistributedCache distributedCache,
            IOptions<ADHCacheOptions> cacheOptions,
            ILogger<ADHCacheService> logger)
        {
            _distributedCache = distributedCache;
            _cacheOptions = cacheOptions.Value;
            _logger = logger;
        }

        /// <summary>
        /// 👈 修复：完全匹配接口 + 加入日志 + 空数据不缓存
        /// </summary>
        public async Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, DistributedCacheEntryOptions options = null)
        {
            try
            {
                // 1. 读缓存
                var cachedBytes = await _distributedCache.GetAsync(key);
                if (cachedBytes != null)
                {
                    try
                    {
                        var value = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(Encoding.UTF8.GetString(cachedBytes));
                        _logger.LogInformation($"✅ 缓存命中 | Key: {key}");
                        return value;
                    }
                    catch
                    {
                        _logger.LogWarning($"⚠️ 缓存反序列化失败，删除旧缓存 | Key: {key}");
                        await _distributedCache.RemoveAsync(key);
                    }
                }

                _logger.LogInformation($"🔍 缓存未命中，查询数据库 | Key: {key}");

                // 2. 读数据库
                var result = await factory();

                // 3. 统计条数（日志用）
                int count = 0;
                if (result != null)
                {
                    if (result is System.Collections.IEnumerable en)
                        count = en.Cast<object>().Count();
                    else
                        count = 1;
                }

                _logger.LogInformation($"📊 数据库返回 {count} 条 | Key: {key}");

                // 4. 👈 重要修复：只有 >0 条才写入缓存！
                if (result != null && count > 0)
                {
                    var cacheOptions = options ?? new DistributedCacheEntryOptions
                    {
                        SlidingExpiration = TimeSpan.FromSeconds(_cacheOptions.PositionsCacheSlidingExpirationSeconds)
                    };

                    var json = Newtonsoft.Json.JsonConvert.SerializeObject(result);
                    var bytes = Encoding.UTF8.GetBytes(json);
                    await _distributedCache.SetAsync(key, bytes, cacheOptions);

                    _logger.LogInformation($"💾 写入缓存成功 | Key: {key} | 条数: {count}");
                }
                else
                {
                    _logger.LogWarning($"⚠️ 数据为空，不写入缓存 | Key: {key}");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ 缓存操作异常 | Key: {key}");
                throw;
            }
        }

        public async Task RemoveAsync(string key)
        {
            _logger.LogInformation($"🗑️ 主动删除缓存 | Key: {key}");
            await _distributedCache.RemoveAsync(key);
        }

        public async Task RemoveByPatternAsync(string pattern)
        {
            _logger.LogInformation($"🗑️ 按模式删除缓存 | Pattern: {pattern}");

            if (_distributedCache is AbpRedisCache redisCache)
            {
                try
                {
                    var connection = GetRedisConnection(redisCache);
                    if (connection != null)
                    {
                        var database = connection.GetDatabase();
                        var endpoints = connection.GetEndPoints();
                        if (endpoints.Length > 0)
                        {
                            var server = connection.GetServer(endpoints.First());
                            var cursor = 0L;
                            var deleted = 0;

                            do
                            {
                                var keys = server.Keys(database.Database, pattern, 1000, cursor).ToList();
                                if (keys.Any())
                                {
                                    foreach (var k in keys)
                                    {
                                        await database.KeyDeleteAsync(k);
                                        deleted++;
                                    }
                                }
                                cursor = 0;
                            } while (cursor != 0);

                            _logger.LogInformation($"🗑️ 模式删除完成，共删除 {deleted} 条 | Pattern: {pattern}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"❌ 模式删除缓存失败 | Pattern: {pattern}");
                }
            }
            else
            {
                _logger.LogWarning($"⚠️ 仅 Redis 支持模式删除 | Pattern: {pattern}");
            }
        }

        public async Task RemoveByPatternWithLuaAsync(string pattern)
        {
            _logger.LogInformation($"🗑️ Lua 批量删除缓存 | Pattern: {pattern}");

            if (_distributedCache is AbpRedisCache redisCache)
            {
                try
                {
                    var connection = GetRedisConnection(redisCache);
                    if (connection != null)
                    {
                        var db = connection.GetDatabase();
                        var script = @"
                            local keys = redis.call('SCAN', 0, 'MATCH', ARGV[1])[2]
                            for _, k in ipairs(keys) do
                                redis.call('DEL', k)
                            end
                            return #keys
                        ";
                        var deleted = (long)await db.ScriptEvaluateAsync(script, Array.Empty<RedisKey>(), new[] { (RedisValue)pattern });
                        _logger.LogInformation($"🗑️ Lua 删除完成，共删除 {deleted} 条 | Pattern: {pattern}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"❌ Lua 删除失败 | Pattern: {pattern}");
                }
            }
        }

        public async Task<int> RemoveByPatternBatchAsync(string pattern, int batchSize = 100)
        {
            int total = 0;
            _logger.LogInformation($"🗑️ 分批删除缓存 | Pattern: {pattern}");

            if (_distributedCache is AbpRedisCache redisCache)
            {
                try
                {
                    var connection = GetRedisConnection(redisCache);
                    if (connection != null)
                    {
                        var db = connection.GetDatabase();
                        var server = connection.GetServer(connection.GetEndPoints().First());
                        long cursor = 0;

                        do
                        {
                            var keys = server.Keys(db.Database, pattern, batchSize, cursor).ToList();
                            if (keys.Any())
                            {
                                var batch = db.CreateBatch();
                                foreach (var k in keys) batch.KeyDeleteAsync(k);
                                batch.Execute();
                                total += keys.Count;
                            }
                            cursor = 0;
                        } while (cursor != 0);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"❌ 分批删除失败 | Pattern: {pattern}");
                }
            }

            _logger.LogInformation($"🗑️ 分批删除完成，共删除 {total} 条 | Pattern: {pattern}");
            return total;
        }

        private IConnectionMultiplexer? GetRedisConnection(AbpRedisCache redisCache)
        {
            try
            {
                var field = typeof(AbpRedisCache).GetField("_connectionMultiplexer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                return field?.GetValue(redisCache) as IConnectionMultiplexer;
            }
            catch
            {
                return null;
            }
        }
    }
}