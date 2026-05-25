// DCS_WebHMI.Domain/ADH/ADHMeasurementConfig.cs
using DCS_WebHMI.Domain.Entities;
using DCS_WebHMI.EntityFrameworkCore.ADH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DCS_WebHMI.Cache.ADH
{
    /// <summary>
    /// 测量点优先级
    /// </summary>
    public enum MeasurementPriority
    {
        Critical = 1,      // 关键数据（始终缓存）
        High = 2,          // 高频使用（缓存30分钟）
        Normal = 3,        // 正常使用（缓存2小时）
        Low = 4,           // 低频使用（缓存24小时）
        Archive = 5        // 归档数据（不缓存，直接查库）
    }

    /// <summary>
    /// 测量点配置管理器
    /// </summary>
    public static class ADHMeasurementConfigManager
    {
        // 常用测量点配置（高频使用的点）
        private static readonly HashSet<string> CommonlyUsedMeasurements = new(StringComparer.OrdinalIgnoreCase)
        {
            // 厚度相关
            "THICKNESS",
            "GAUGE",
            "THK",
            
            // 宽度相关
            "WIDTH",
            "WDTH",
            
            // 张力相关
            "TENSION",
            "TENS",
            
            // 温度相关
            "TEMPERATURE",
            "TEMP",
            "CTEMP",
            
            // 速度相关
            "SPEED",
            "VELOCITY",
            
            // 平直度相关
            "FLATNESS",
            "FLAT",
            
            // 轮廓相关
            "PROFILE",
            "PROF",
            
            // 凸度相关
            "CROWN",
            "CRWN",
            
            // 轧制力相关
            "ROLLING_FORCE",
            "FORCE",
            
            // 功率相关
            "POWER",
            "PWR"
        };

        // 测量点优先级配置
        private static readonly Dictionary<string, MeasurementPriority> PriorityConfig =
            new(StringComparer.OrdinalIgnoreCase)
        {
            // 关键数据（实时监控）- 10分钟缓存
            { "THICKNESS", MeasurementPriority.Critical },
            { "GAUGE", MeasurementPriority.Critical },
            { "WIDTH", MeasurementPriority.Critical },
            { "TENSION", MeasurementPriority.Critical },
            { "ROLLING_FORCE", MeasurementPriority.Critical },
            
            // 高频数据 - 30分钟缓存
            { "TEMPERATURE", MeasurementPriority.High },
            { "SPEED", MeasurementPriority.High },
            { "FLATNESS", MeasurementPriority.High },
            { "POWER", MeasurementPriority.High },
            
            // 正常数据 - 2小时缓存
            { "PROFILE", MeasurementPriority.Normal },
            { "CROWN", MeasurementPriority.Normal },
            
            // 默认优先级
            { "DEFAULT", MeasurementPriority.Low }
        };

        // 从数据库动态加载的配置（可选）
        private static Dictionary<string, MeasurementConfig> _dynamicConfigs;
        private static readonly object _lockObj = new object();
        private static DateTime _lastLoadTime = DateTime.MinValue;
        private static readonly TimeSpan _configRefreshInterval = TimeSpan.FromHours(1);

        /// <summary>
        /// 测量点配置
        /// </summary>
        public class MeasurementConfig
        {
            public string ValueName { get; set; }
            public string LongName { get; set; }
            public string Unit { get; set; }
            public int LocationCode { get; set; }
            public MeasurementPriority Priority { get; set; }
            public bool IsCommonlyUsed { get; set; }
            public int DisplayOrder { get; set; }
        }

        /// <summary>
        /// 获取所有常用测量点名称
        /// </summary>
        public static List<string> GetCommonlyUsedMeasurements()
        {
            return CommonlyUsedMeasurements.ToList();
        }

        /// <summary>
        /// 获取所有常用测量点（带配置信息）
        /// </summary>
        public static List<MeasurementConfig> GetCommonlyUsedMeasurementConfigs()
        {
            var configs = new List<MeasurementConfig>();

            foreach (var name in CommonlyUsedMeasurements)
            {
                configs.Add(new MeasurementConfig
                {
                    ValueName = name,
                    Priority = GetPriority(name),
                    IsCommonlyUsed = true,
                    LongName = GetLongName(name),
                    Unit = GetUnit(name)
                });
            }

            return configs.OrderBy(c => c.DisplayOrder).ToList();
        }

        /// <summary>
        /// 检查是否为常用测量点
        /// </summary>
        public static bool IsCommonlyUsed(string measurementName)
        {
            if (string.IsNullOrWhiteSpace(measurementName))
                return false;

            return CommonlyUsedMeasurements.Contains(measurementName);
        }

        /// <summary>
        /// 获取测量点优先级
        /// </summary>
        public static MeasurementPriority GetPriority(string measurementName)
        {
            if (string.IsNullOrWhiteSpace(measurementName))
                return MeasurementPriority.Low;

            // 先尝试精确匹配
            if (PriorityConfig.TryGetValue(measurementName, out var priority))
                return priority;

            // 尝试模糊匹配（根据名称包含的关键字）
            var upperName = measurementName.ToUpper();
            if (upperName.Contains("THICK") || upperName.Contains("GAUGE"))
                return MeasurementPriority.Critical;
            if (upperName.Contains("WIDTH"))
                return MeasurementPriority.Critical;
            if (upperName.Contains("TENSION"))
                return MeasurementPriority.Critical;
            if (upperName.Contains("TEMP"))
                return MeasurementPriority.High;
            if (upperName.Contains("SPEED") || upperName.Contains("VEL"))
                return MeasurementPriority.High;
            if (upperName.Contains("FLAT"))
                return MeasurementPriority.High;

            // 返回默认优先级
            return PriorityConfig["DEFAULT"];
        }

        /// <summary>
        /// 获取缓存过期时间（秒）
        /// </summary>
        public static int GetCacheExpirationSeconds(MeasurementPriority priority)
        {
            return priority switch
            {
                MeasurementPriority.Critical => 600,    // 10分钟
                MeasurementPriority.High => 1800,       // 30分钟
                MeasurementPriority.Normal => 7200,     // 2小时
                MeasurementPriority.Low => 86400,       // 24小时
                MeasurementPriority.Archive => 0,       // 不缓存
                _ => 3600
            };
        }

        /// <summary>
        /// 获取缓存键前缀
        /// </summary>
        public static string GetCacheKeyPrefix(MeasurementPriority priority)
        {
            return priority switch
            {
                MeasurementPriority.Critical => "ADH:Critical:",
                MeasurementPriority.High => "ADH:High:",
                MeasurementPriority.Normal => "ADH:Normal:",
                MeasurementPriority.Low => "ADH:Low:",
                MeasurementPriority.Archive => "ADH:Archive:",
                _ => "ADH:Default:"
            };
        }

        /// <summary>
        /// 获取测量点的长名称（从数据库或配置获取）
        /// </summary>
        public static string GetLongName(string measurementName)
        {
            // 这里可以从数据库加载，或使用默认映射
            return measurementName switch
            {
                "THICKNESS" => "厚度",
                "GAUGE" => "厚度",
                "WIDTH" => "宽度",
                "TENSION" => "张力",
                "TEMPERATURE" => "温度",
                "SPEED" => "速度",
                "FLATNESS" => "平直度",
                "PROFILE" => "轮廓",
                "CROWN" => "凸度",
                "ROLLING_FORCE" => "轧制力",
                "POWER" => "功率",
                _ => measurementName
            };
        }

        /// <summary>
        /// 获取测量点的单位
        /// </summary>
        public static string GetUnit(string measurementName)
        {
            return measurementName switch
            {
                "THICKNESS" => "mm",
                "GAUGE" => "mm",
                "WIDTH" => "mm",
                "TENSION" => "kN",
                "TEMPERATURE" => "°C",
                "SPEED" => "m/s",
                "FLATNESS" => "I-unit",
                "PROFILE" => "μm",
                "CROWN" => "μm",
                "ROLLING_FORCE" => "MN",
                "POWER" => "kW",
                _ => ""
            };
        }

        /// <summary>
        /// 动态加载配置（从数据库）
        /// </summary>
        public static async Task LoadDynamicConfigsAsync(ADHContext dbContext)
        {
            lock (_lockObj)
            {
                // 检查是否需要刷新
                if (DateTime.Now - _lastLoadTime < _configRefreshInterval && _dynamicConfigs != null)
                    return;
            }

            try
            {
                var configs = await dbContext.Set<ADH_CONF_DATA>()
                    .AsNoTracking()
                    .Where(c => c.VALUE_NAME != null && c.AVAILABILITY == "1")
                    .Select(c => new { c.VALUE_NAME, c.VAL_LONGNAME, c.UNIT, c.VAL_MEAS_LOC_NUM })
                    .ToListAsync();

                var newConfigs = new Dictionary<string, MeasurementConfig>(StringComparer.OrdinalIgnoreCase);

                foreach (var config in configs)
                {
                    newConfigs[config.VALUE_NAME] = new MeasurementConfig
                    {
                        ValueName = config.VALUE_NAME,
                        LongName = config.VAL_LONGNAME,
                        Unit = config.UNIT,
                        LocationCode =(int)(config.VAL_MEAS_LOC_NUM ?? 0),
                        Priority = GetPriority(config.VALUE_NAME),
                        IsCommonlyUsed = IsCommonlyUsed(config.VALUE_NAME)
                    };
                }

                lock (_lockObj)
                {
                    _dynamicConfigs = newConfigs;
                    _lastLoadTime = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                // 日志记录
                Console.WriteLine($"加载动态配置失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取所有测量点配置（从动态加载的配置）
        /// </summary>
        public static IReadOnlyDictionary<string, MeasurementConfig> GetAllMeasurementConfigs()
        {
            lock (_lockObj)
            {
                return _dynamicConfigs ?? new Dictionary<string, MeasurementConfig>();
            }
        }

        /// <summary>
        /// 添加自定义常用测量点（运行时添加）
        /// </summary>
        public static void AddCommonlyUsedMeasurement(string measurementName)
        {
            lock (_lockObj)
            {
                CommonlyUsedMeasurements.Add(measurementName);
            }
        }

        /// <summary>
        /// 移除常用测量点
        /// </summary>
        public static void RemoveCommonlyUsedMeasurement(string measurementName)
        {
            lock (_lockObj)
            {
                CommonlyUsedMeasurements.Remove(measurementName);
            }
        }

        /// <summary>
        /// 批量设置常用测量点
        /// </summary>
        public static void SetCommonlyUsedMeasurements(IEnumerable<string> measurementNames)
        {
            lock (_lockObj)
            {
                CommonlyUsedMeasurements.Clear();
                foreach (var name in measurementNames)
                {
                    CommonlyUsedMeasurements.Add(name);
                }
            }
        }

        /// <summary>
        /// 获取常用测量点数量
        /// </summary>
        public static int GetCommonlyUsedCount()
        {
            return CommonlyUsedMeasurements.Count;
        }

        /// <summary>
        /// 获取所有优先级分类的测量点
        /// </summary>
        public static Dictionary<MeasurementPriority, List<string>> GetMeasurementsByPriority()
        {
            var result = new Dictionary<MeasurementPriority, List<string>>();

            foreach (MeasurementPriority priority in Enum.GetValues(typeof(MeasurementPriority)))
            {
                result[priority] = new List<string>();
            }

            // 这里可以从动态配置中获取
            if (_dynamicConfigs != null)
            {
                foreach (var config in _dynamicConfigs.Values)
                {
                    result[config.Priority].Add(config.ValueName);
                }
            }

            return result;
        }
    }
}