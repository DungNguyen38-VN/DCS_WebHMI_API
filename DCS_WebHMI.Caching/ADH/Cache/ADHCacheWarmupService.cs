using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Application.Contracts.Shared.Mapping;
using DCS_WebHMI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using DCS_WebHMI.EntityFrameworkCore.ADH;

namespace DCS_WebHMI.Cache.ADH
{
    public class ADHCacheWarmupService : IHostedService, ITransientDependency
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ADHCacheWarmupService> _logger;
        private readonly CachePersistenceService _cachePersistence;

        public ADHCacheWarmupService(
            IServiceProvider serviceProvider,
            ILogger<ADHCacheWarmupService> logger,
            CachePersistenceService cachePersistence)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _cachePersistence = cachePersistence;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("开始缓存预热...");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var cacheService = scope.ServiceProvider.GetRequiredService<ADHPriorityCacheService>();
                var repository = scope.ServiceProvider.GetRequiredService<IADHMVRepository>();

                // 1. 预热元数据
                await WarmupMetadataCacheAsync(cacheService);

                // 2. 恢复缓存
                var restored = await _cachePersistence.RestoreCacheAsync();
                if (restored)
                {
                    _logger.LogInformation("从持久化存储恢复缓存成功");
                }

                _logger.LogInformation("缓存预热完成 ✅");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "缓存预热失败 ❌");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("缓存服务停止");
            return Task.CompletedTask;
        }

        //private async Task WarmupMetadataCacheAsync(ADHPriorityCacheService cacheService)
        //{
        //    _logger.LogInformation("预热元数据缓存...");

        //    await cacheService.GetOrAddAsync<List<PositionOptionDto>>(
        //        "DEFAULT",
        //        "ADH:Metadata:AllPositions",
        //        async () => PositionMapping.GetAllPositionNames()
        //            .Select(name => new PositionOptionDto
        //            {
        //                Name = name,
        //                Code = PositionMapping.GetCodeByName(name) ?? 0
        //            }).ToList());

        //    var allPositions = PositionMapping.GetAllPositionNames();
        //    foreach (var position in allPositions)
        //    {
        //        var cacheKey = $"ADH:Metadata:PositionMeasurements:{position.ToLower()}";
        //        await cacheService.GetOrAddAsync<List<MeasurementOptionDto>>(
        //            "DEFAULT",
        //            cacheKey,
        //            async () => await LoadMeasurementValuesFromDbAsync(position));
        //    }

        //    _logger.LogInformation("元数据缓存预热完成，共 {Count} 个位置", allPositions.Count);
        //}

        private async Task WarmupMetadataCacheAsync(ADHPriorityCacheService cacheService)
        {
            _logger.LogInformation("预热元数据缓存...");

            await cacheService.GetOrAddAsync<List<PositionOptionDto>>(
                "DEFAULT",
                "ADH:Metadata:AllPositions",
                async () =>
                {
                    // 在这里展开 lambda，添加日志输出每个 name 和 code
                    var positionDtos = PositionMapping.GetAllPositionNames()
                        .Select(name =>
                        {
                            var code = PositionMapping.GetCodeByName(name) ?? 0;

                            // ✅ 日志：打印每一个岗位名称和编码
                            _logger.LogInformation("位置信息 => 名称：{PositionName}，编码：{PositionCode}", name, code);

                            return new PositionOptionDto
                            {
                                Name = name,
                                Code = code
                            };
                        }).ToList();

                    return positionDtos;
                });

            var allPositions = PositionMapping.GetAllPositionNames();
            foreach (var position in allPositions)
            {
                var cacheKey = $"ADH:Metadata:PositionMeasurements:{position.ToLower()}";
                await cacheService.GetOrAddAsync<List<MeasurementOptionDto>>(
                    "DEFAULT",
                    cacheKey,
                    async () => await LoadMeasurementValuesFromDbAsync(position));
            }

            _logger.LogInformation("元数据缓存预热完成，共 {Count} 个位置", allPositions.Count);
        }

        private async Task<List<MeasurementOptionDto>> LoadMeasurementValuesFromDbAsync(string positionName)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var adhContext = scope.ServiceProvider.GetService<ADHContext>();

                int? locationCode = string.Equals(positionName, "all", StringComparison.OrdinalIgnoreCase)
                    ? null : PositionMapping.GetCodeByName(positionName);

                var query = adhContext.Set<ADH_CONF_DATA>().AsNoTracking()
                    .Where(c => c.VALUE_NAME != null && c.AVAILABILITY == "1");

                if (locationCode.HasValue)
                    query = query.Where(c => c.VAL_MEAS_LOC_NUM == locationCode.Value);

                return await query
                    .Select(c => new MeasurementOptionDto
                    {
                        MVName = c.VALUE_NAME,
                        longMVName = c.VAL_LONGNAME,
                        unit = c.UNIT,
                        locationCode = (int)(c.VAL_MEAS_LOC_NUM ?? 0),
                        priority = ADHMeasurementConfigManager.GetPriority(c.VALUE_NAME).ToString(),
                        isCommonlyUsed = ADHMeasurementConfigManager.IsCommonlyUsed(c.VALUE_NAME)
                    })
                    .Distinct()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "加载测量点配置失败：{Position}", positionName);
                return new List<MeasurementOptionDto>();
            }
        }

        // 暂时屏蔽需要DB的方法，避免启动报错
        private async Task WarmupRecentCoilsDataAsync(ADHContext adhContext, ADHPriorityCacheService cacheService, IADHMVRepository repository)
        {
            await Task.CompletedTask;
        }

        private async Task WarmupCommonMeasurementConfigsAsync(ADHContext adhContext, ADHPriorityCacheService cacheService)
        {
            await Task.CompletedTask;
        }
    }
}