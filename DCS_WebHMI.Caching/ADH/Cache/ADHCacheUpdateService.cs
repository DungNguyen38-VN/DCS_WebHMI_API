// DCS_WebHMI.Domain/ADH/Cache/ADHCacheUpdateService.cs
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus;
using Volo.Abp.Domain.Entities.Events;

namespace DCS_WebHMI.Cache.ADH
{
    /// <summary>
    /// 实时缓存更新服务
    /// </summary>
    public interface IADHCacheUpdateService : ITransientDependency
    {
        Task OnNewDataReceivedAsync(string exCoilId, string measurementName);
        Task OnConfigurationChangedAsync(string valueName);
        Task InvalidateCoilCacheAsync(string exCoilId);
    }

    /// <summary>
    /// 新数据到达事件
    /// </summary>
    public class NewADHDataEto
    {
        public string ExCoilId { get; set; }
        public string MeasurementName { get; set; }
        public DateTime ReceivedTime { get; set; }
    }

    /// <summary>
    /// 配置变更事件
    /// </summary>
    public class ADHConfigChangedEto
    {
        public string ValueName { get; set; }
        public DateTime ChangedTime { get; set; }
    }

    public class ADHCacheUpdateService : IADHCacheUpdateService, ILocalEventHandler<NewADHDataEto>, ILocalEventHandler<ADHConfigChangedEto>
    {
        private readonly ADHPriorityCacheService _cacheService;
        private readonly ILogger<ADHCacheUpdateService> _logger;
        private readonly CachePersistenceService _cachePersistence;

        public ADHCacheUpdateService(
            ADHPriorityCacheService cacheService,
            ILogger<ADHCacheUpdateService> logger,
            CachePersistenceService cachePersistence)
        {
            _cacheService = cacheService;
            _logger = logger;
            _cachePersistence = cachePersistence;
        }

        /// <summary>
        /// 处理新数据到达事件
        /// </summary>
        public async Task HandleEventAsync(NewADHDataEto eventData)
        {
            _logger.LogInformation("收到新数据事件: 钢卷 {ExCoilId}, 测量点 {MeasurementName}",
                eventData.ExCoilId, eventData.MeasurementName);

            // 只更新常用测量点的缓存
            if (ADHMeasurementConfigManager.IsCommonlyUsed(eventData.MeasurementName))
            {
                // 使旧的缓存失效
                await InvalidateMeasurementCacheAsync(eventData.ExCoilId, eventData.MeasurementName);

                // 可选：主动加载新数据到缓存
                // await LoadNewDataToCacheAsync(eventData.ExCoilId, eventData.MeasurementName);
            }
        }

        /// <summary>
        /// 处理配置变更事件
        /// </summary>
        public async Task HandleEventAsync(ADHConfigChangedEto eventData)
        {
            _logger.LogInformation("配置变更: {ValueName}", eventData.ValueName);

            // 清除配置缓存
            var configCacheKey = $"ADH:Config:{eventData.ValueName}";
            await _cacheService.RemoveAsync(eventData.ValueName, configCacheKey);

            // 清除受影响的测量值列表缓存
            await _cacheService.RemoveAsync("DEFAULT", $"ADH:Metadata:PositionMeasurements:all");
        }

        /// <summary>
        /// 新数据到达时主动更新缓存
        /// </summary>
        public async Task OnNewDataReceivedAsync(string exCoilId, string measurementName)
        {
            await HandleEventAsync(new NewADHDataEto
            {
                ExCoilId = exCoilId,
                MeasurementName = measurementName,
                ReceivedTime = DateTime.Now
            });
        }

        /// <summary>
        /// 配置变更时更新缓存
        /// </summary>
        public async Task OnConfigurationChangedAsync(string valueName)
        {
            await HandleEventAsync(new ADHConfigChangedEto
            {
                ValueName = valueName,
                ChangedTime = DateTime.Now
            });
        }

        /// <summary>
        /// 使整个钢卷的缓存失效
        /// </summary>
        public async Task InvalidateCoilCacheAsync(string exCoilId)
        {
            _logger.LogInformation("使钢卷 {ExCoilId} 的缓存失效", exCoilId);
            await _cacheService.RemoveByCoilAsync(exCoilId);
        }

        private async Task InvalidateMeasurementCacheAsync(string exCoilId, string measurementName)
        {
            // 使该钢卷下该测量点的所有缓存失效
            var pattern = $"{exCoilId}:{measurementName}:";
            await _cacheService.RemoveAsync(measurementName, pattern);
        }

        private async Task LoadNewDataToCacheAsync(string exCoilId, string measurementName)
        {
            // 主动加载新数据到缓存
            // 这里需要注入 repository
            _logger.LogDebug("主动加载新数据到缓存: {ExCoilId}/{MeasurementName}", exCoilId, measurementName);
        }
    }
}