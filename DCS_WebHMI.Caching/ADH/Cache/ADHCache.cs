using Volo.Abp.Caching;
using Microsoft.Extensions.Caching.Distributed;
using System;

namespace DCS_WebHMI.Cache.ADH
{
    /// <summary>
    /// ADH 缓存键定义
    /// </summary>
    public static class ADHCacheKeys
    {
        private const string PREFIX = "ADH";
        /// <summary>
        /// 所有位置列表缓存键
        /// </summary>
        public const string AllPositions = "ADH:Positions";

        /// <summary>
        /// 位置测量值列表缓存键模板
        /// </summary>
        public const string PositionMeasurements = "ADH:PositionMeasurements:{0}";

        /// <summary>
        /// 测量值配置缓存键模板
        /// </summary>
        public const string MeasurementConfig = "ADH:MeasurementConfig:{0}";

        /// <summary>
        /// 所有测量值配置缓存键
        /// </summary>
        public const string AllMeasurementConfigs = "ADH:AllMeasurementConfigs";
    }

    /// <summary>
    /// ADH 缓存配置选项
    /// </summary>
    public class ADHCacheOptions
    {
       
        /// <summary>
        /// 位置列表缓存过期时间（秒），默认 3600 秒（1小时）
        /// </summary>
        public int PositionsCacheSlidingExpirationSeconds { get; set; } = 3600;

        /// <summary>
        /// 测量值配置缓存过期时间（秒），默认 3600 秒（1小时）
        /// </summary>
        public int MeasurementConfigCacheSlidingExpirationSeconds { get; set; } = 3600;

        /// <summary>
        /// 测量数据缓存过期时间（秒），默认 300 秒（5分钟）
        /// </summary>
        public int MeasurementDataCacheAbsoluteExpirationSeconds { get; set; } = 300;
    }
}