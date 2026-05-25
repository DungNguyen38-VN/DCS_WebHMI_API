using DCS_WebHMI.Cache.ADH;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Caching.StackExchangeRedis;
using Volo.Abp.Modularity;

namespace DCS_WebHMI.Cache
{
    [DependsOn(typeof(AbpCachingStackExchangeRedisModule))]
    public class DCS_WebHMICacheModule : AbpModule  // 必须叫 xxxModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            // 1. Redis
            Configure<RedisCacheOptions>(options =>
            {
                var configuration = context.Services.GetConfiguration();
                options.Configuration = configuration["Redis:Configuration"] ?? "127.0.0.1:6379";
                options.InstanceName = configuration["Redis:InstanceName"] ?? "ADH_";
            });

            // 2. 配置
            Configure<ADHCacheOptions>(options =>
            {
                var configuration = context.Services.GetConfiguration();
                options.PositionsCacheSlidingExpirationSeconds = configuration.GetValue<int>("ADHCache:PositionsCacheSlidingExpirationSeconds", 3600);
                options.MeasurementConfigCacheSlidingExpirationSeconds = configuration.GetValue<int>("ADHCache:MeasurementConfigCacheSlidingExpirationSeconds", 3600);
                options.MeasurementDataCacheAbsoluteExpirationSeconds = configuration.GetValue<int>("ADHCache:MeasurementDataCacheAbsoluteExpirationSeconds", 300);
            });

            // 3. 核心服务注册（你报错的根源）
            context.Services.AddTransient<IADHCacheService, ADHCacheService>();
            context.Services.AddTransient<ADHPriorityCacheService, ADHPriorityCacheService>();
            context.Services.AddTransient<CachePersistenceService, CachePersistenceService>();
            context.Services.AddTransient<IADHCacheUpdateService, ADHCacheUpdateService>();
            context.Services.AddTransient<IAdaptiveCacheService, AdaptivePriorityCacheService>();

            context.Services.AddSingleton<ICacheAccessStatisticsService, CacheAccessStatisticsService>();

            // 4. 后台服务
            context.Services.AddHostedService<ADHCacheWarmupService>();
            context.Services.AddHostedService<ADHCacheRefreshService>();
            context.Services.AddHostedService<AutoCacheSaveService>();
            context.Services.AddHostedService<GracefulShutdownService>();
            context.Services.AddHostedService<CacheHeatMaintenanceService>();

            // 5. 内存缓存
            context.Services.AddMemoryCache(options =>
            {
                options.SizeLimit = 1024 * 1024 * 1000;
                options.ExpirationScanFrequency = TimeSpan.FromMinutes(5);
            });
        }

        public override void OnApplicationInitialization(ApplicationInitializationContext context)
        {
            var logger = context.ServiceProvider.GetRequiredService<ILogger<DCS_WebHMICacheModule>>();
            logger.LogInformation("========== ADH 缓存模块初始化完成 ==========");
        }
    }
}