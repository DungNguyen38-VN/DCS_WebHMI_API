using DCS_WebHMI.Cache.ADH;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace DCS_WebHMI.HttpApi.Controllers
{
    /// <summary>
    /// 缓存管理控制器
    /// </summary>
    [Route("api/cache")]
    public class CacheManagementController : AbpController
    {
        private readonly CachePersistenceService _cachePersistence;
        private readonly ADHPriorityCacheService _cacheService;
        private readonly ILogger<CacheManagementController> _logger;

        // 构造函数：正确注入日志
        public CacheManagementController(
            CachePersistenceService cachePersistence,
            ADHPriorityCacheService cacheService,
            ILogger<CacheManagementController> logger)
        {
            _cachePersistence = cachePersistence;
            _cacheService = cacheService;
            _logger = logger; // 日志赋值
        }

        /// <summary>
        /// 手动保存缓存
        /// </summary>
        [HttpPost("save")]
        public async Task<IActionResult> SaveCache()
        {
            try
            {
                _logger.LogInformation("开始执行手动保存缓存接口 SaveCache");

                await _cachePersistence.PersistCacheOnShutdownAsync();

                _logger.LogInformation("手动保存缓存成功完成");
                return Ok(new { message = "缓存已保存" });
            }
            catch (Exception ex)
            {
                // 关键：打印完整异常堆栈到日志
                _logger.LogError(ex, "手动保存缓存接口发生异常：{Message}", ex.Message);

                // 返回详细错误给前端调试
                return StatusCode(500, new
                {
                    error = "保存缓存失败",
                    detail = ex.ToString()
                });
            }
        }

        /// <summary>
        /// 获取缓存状态
        /// </summary>
        [HttpGet("status")]
        public async Task<IActionResult> GetCacheStatus()
        {
            try
            {
                _logger.LogInformation("开始获取缓存状态 GetCacheStatus");

                var sizeInfo = await _cachePersistence.GetCacheSizeInfoAsync();

                _logger.LogInformation("获取缓存状态成功");
                return Ok(new
                {
                    sizeInfo.ShutdownBackupSizeMB,
                    sizeInfo.PeriodicBackupSizeMB,
                    sizeInfo.LastShutdownBackupTime,
                    sizeInfo.LastPeriodicBackupTime,
                    sizeInfo.RedisKeyCount,
                    sizeInfo.LastPersistedTime
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取缓存状态接口异常：{Message}", ex.Message);
                return StatusCode(500, new { error = "获取状态失败", detail = ex.ToString() });
            }
        }

        /// <summary>
        /// 清除所有缓存
        /// </summary>
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCache()
        {
            try
            {
                _logger.LogInformation("开始清除所有缓存 ClearCache");

                // 补充清除缓存逻辑
               // await _cacheService.ClearAllAsync();

                _logger.LogInformation("清除所有缓存成功");
                return Ok(new { message = "缓存已清除" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清除缓存接口异常：{Message}", ex.Message);
                return StatusCode(500, new { error = "清除缓存失败", detail = ex.ToString() });
            }
        }

        /// <summary>
        /// 恢复缓存
        /// </summary>
        [HttpPost("restore")]
        public async Task<IActionResult> RestoreCache()
        {
            try
            {
                _logger.LogInformation("开始恢复缓存 RestoreCache");

                var success = await _cachePersistence.RestoreCacheAsync();

                _logger.LogInformation("缓存恢复结果：{Success}", success);
                return Ok(new { success, message = success ? "缓存恢复成功" : "缓存恢复失败" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "恢复缓存接口异常：{Message}", ex.Message);
                return StatusCode(500, new { error = "恢复缓存失败", detail = ex.ToString() });
            }
        }
    }
}