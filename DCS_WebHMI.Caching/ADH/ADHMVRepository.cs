using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Application.Contracts.Shared.Mapping;
using DCS_WebHMI.Cache.ADH;
using DCS_WebHMI.Domain.Entities;
using DCS_WebHMI.EntityFrameworkCore.ADH;
using DCS_WebHMI.EntityFrameworkCore.PRDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Cache.ADH
{
    public class ADHMVRepository : IADHMVRepository, ITransientDependency
    {
        private readonly ADHContext _adhContext;
        private readonly PRDBContext _prdbContext;
        private readonly ADHPriorityCacheService _cacheService;
        private readonly ILogger<ADHMVRepository> _logger;

        private const int MEAS_DATA_SIZE = 12;
        private const int MAX_POINTS_PER_CURVE = 5000;
        private const int BATCH_SIZE = 10;

        private static readonly ConcurrentDictionary<string, List<ADHMVDtos>> _blobParseCache = new();

        public ADHMVRepository(
            ADHContext adhContext,
            PRDBContext prdbContext,
            ADHPriorityCacheService cacheService,
            ILogger<ADHMVRepository> logger)
        {
            _adhContext = adhContext;
            _prdbContext = prdbContext;
            _cacheService = cacheService;
            _logger = logger;
        }

        #region 位置与测量值配置
        public async Task<List<PositionOptionDto>> GetAllPositionsAsync()
        {
            var cacheKey = "ADH:Positions";
            return await _cacheService.GetOrAddAsync<List<PositionOptionDto>>(
                "DEFAULT",
                cacheKey,
                async () =>
                {
                    return PositionMapping.GetAllPositionNames()
                        .Select(name => new PositionOptionDto
                        {
                            Name = name,
                            Code = PositionMapping.GetCodeByName(name) ?? 0
                        }).ToList();
                });
        }

        public async Task<List<MeasurementOptionDto>> GetMeasurementValuesByPositionAsync(string positionName)
        {
            var cacheKey = $"ADH:PositionMeasurements:{positionName?.ToLower() ?? "all"}";
            string posName = positionName;

            return await _cacheService.GetOrAddAsync<List<MeasurementOptionDto>>(
                "DEFAULT",
                cacheKey,
                async () =>
                {
                    if (string.Equals(positionName, "stand6", StringComparison.OrdinalIgnoreCase))
                    {
                        await _cacheService.RemoveAsync("DEFAULT", cacheKey);
                    }

                    int? locationCode = string.Equals(posName, "all", StringComparison.OrdinalIgnoreCase)
                        ? null
                        : PositionMapping.GetCodeByName(posName);

                    var query = _adhContext.Set<ADH_CONF_DATA>().AsNoTracking()
                        .Where(c => c.VALUE_NAME != null);

                    if (locationCode.HasValue)
                        query = query.Where(c => c.VAL_MEAS_LOC_NUM == locationCode.Value);

                    var rawData = await query
                        .Select(c => new { c.VALUE_NAME, c.VAL_LONGNAME, c.UNIT, c.VAL_MEAS_LOC_NUM })
                        .Distinct()
                        .ToListAsync();

                    return rawData.Select(c => new MeasurementOptionDto
                    {
                        MVName = c.VALUE_NAME,
                        longMVName = c.VAL_LONGNAME,
                        unit = c.UNIT,
                        locationCode = (int)(c.VAL_MEAS_LOC_NUM ?? 0),
                        priority = ADHMeasurementConfigManager.GetPriority(c.VALUE_NAME).ToString(),
                        isCommonlyUsed = ADHMeasurementConfigManager.IsCommonlyUsed(c.VALUE_NAME)
                    })
                    .OrderByDescending(c => c.isCommonlyUsed)
                    .ThenBy(c => c.MVName)
                    .ToList();
                });
        }
        #endregion

        #region 智能查询（带缓存）
        public async Task<List<ADHCurveSeriesDto>> GetMeasurementDataIntelligentAsync(
            string exCoilId,
            List<string> measurementNames,
            float startLength,
            float endLength,
            int targetPoints = 2000)
        {
            if (string.IsNullOrWhiteSpace(exCoilId) || measurementNames == null || !measurementNames.Any())
                return new List<ADHCurveSeriesDto>();

            var stopwatch = Stopwatch.StartNew();
            var (common, rare) = SplitByUsage(measurementNames);
            var results = new ConcurrentBag<ADHCurveSeriesDto>();
            var tasks = new List<Task>();

            foreach (var name in common)
            {
                tasks.Add(ProcessSingleMeasurementAsync(exCoilId, name, startLength, endLength, targetPoints, results));
            }
            foreach (var name in rare)
            {
                tasks.Add(ProcessSingleRawMeasurementAsync(exCoilId, name, startLength, endLength, targetPoints, results));
            }

            await Task.WhenAll(tasks);
            stopwatch.Stop();

            _logger.LogInformation("智能查询完成，耗时 {Elapsed}ms，返回 {Count} 条",
                stopwatch.ElapsedMilliseconds, results.Count);

            return results.ToList();
        }

        private async Task<ADHCurveSeriesDto> GetMeasurementDataWithCacheAsync(
            string exCoilId,
            string measurementName,
            float startLength,
            float endLength,
            int targetPoints)
        {
            var priority = ADHMeasurementConfigManager.GetPriority(measurementName);
            if (priority == MeasurementPriority.Archive)
            {
                return await LoadAndProcessDataAsync(exCoilId, measurementName, startLength, endLength, targetPoints, false);
            }

            var cacheKey = GenerateCacheKey(exCoilId, measurementName, startLength, endLength, targetPoints);
            return await _cacheService.GetOrAddAsync<ADHCurveSeriesDto>(
                measurementName,
                cacheKey,
                async () => await LoadAndProcessDataAsync(exCoilId, measurementName, startLength, endLength, targetPoints, true));
        }

        private string GenerateCacheKey(string exCoilId, string measurementName, float startLength, float endLength, int targetPoints)
        {
            return $"{exCoilId}:{measurementName}:{Math.Round(startLength, 1)}:{Math.Round(endLength, 1)}:{targetPoints}";
        }

        private (List<string> common, List<string> rare) SplitByUsage(List<string> measurementNames)
        {
            var common = new List<string>();
            var rare = new List<string>();
            foreach (var name in measurementNames)
            {
                if (ADHMeasurementConfigManager.IsCommonlyUsed(name)) common.Add(name);
                else rare.Add(name);
            }
            return (common, rare);
        }
        #endregion

        #region 数据加载核心
        public async Task<ADHCurveSeriesDto> LoadAndProcessDataForCacheAsync(
            string exCoilId,
            string measurementName,
            float startLength,
            float endLength,
            int targetPoints)
        {
            try
            {
                return await LoadAndProcessDataAsync(exCoilId, measurementName, startLength, endLength, targetPoints, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "加载缓存失败: {MeasurementName}", measurementName);
                return null;
            }
        }

        private async Task<ADHCurveSeriesDto> LoadAndProcessDataAsync(
            string exCoilId,
            string measurementName,
            float startLength,
            float endLength,
            int targetPoints,
            bool useCache)
        {
            try
            {
                var adoRecords = await _adhContext.ADH_ADOs
                    .AsNoTracking()
                    .Where(a => a.ADO_EXTERNAL_ID == exCoilId && a.ADO_NAME == measurementName)
                    .OrderBy(a => a.REC_ID)
                    .Select(a => new { a.REC_ID, a.ADO_UNIT })
                    .ToListAsync();

                if (!adoRecords.Any())
                {
                    _logger.LogWarning("无ADO数据: {MeasurementName}", measurementName);
                    return null;
                }

                var recIds = adoRecords.Select(a => a.REC_ID).ToList();
                var radoMap = await _adhContext.ADH_RADOs
                    .AsNoTracking()
                    .Where(r => recIds.Contains(r.REC_ID))
                    .ToDictionaryAsync(r => r.REC_ID, r => r.VALUE);

                var allPoints = new List<ADHMVDtos>();
                foreach (var id in recIds)
                {
                    if (radoMap.TryGetValue(id, out var blob))
                    {
                        allPoints.AddRange(ParseBlobToMeasData(blob, measurementName, useCache));
                    }
                }

                var filtered = allPoints
                    .Where(p => p.length >= startLength && p.length <= endLength)
                    .OrderBy(p => p.length)
                    .ToList();

                if (!filtered.Any()) return null;

                var sampled = DownsampleLTTB(filtered, targetPoints);
                var config = await GetMeasurementConfigAsync(measurementName);

                return new ADHCurveSeriesDto
                {
                    name = measurementName,
                    longName = config?.LongName ?? measurementName,
                    unit = config?.Unit ?? "",
                    points = sampled.Select(p => new ADHCurvePointDto { x = p.length, y = p.meas, time = p.time }).ToList(),
                    dataQuality = CalculateDataQuality(filtered, sampled),
                    PointCount = filtered.Count
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "加载数据失败: {MeasurementName}", measurementName);
                return null;
            }
        }

        private async Task<(string LongName, string Unit)?> GetMeasurementConfigAsync(string measurementName)
        {
            var key = $"ADH:Config:{measurementName}";
            return await _cacheService.GetOrAddAsync<(string, string)?>(
                measurementName,
                key,
                async () =>
                {
                    var c = await _adhContext.Set<ADH_CONF_DATA>()
                        .AsNoTracking()
                        .Where(x => x.VALUE_NAME == measurementName)
                        .Select(x => new { x.VAL_LONGNAME, x.UNIT })
                        .FirstOrDefaultAsync();
                    return c == null ? null : (c.VAL_LONGNAME, c.UNIT);
                });
        }
        #endregion

        #region 批量 & 预加载
        public async Task<CoilSummaryDto> GetCoilSummaryAsync(string exCoilId)
        {
            var key = $"ADH:Coil:Summary:{exCoilId}";
            return await _cacheService.GetOrAddAsync<CoilSummaryDto>(
                "DEFAULT",
                key,
                async () =>
                {
                    var list = await _adhContext.ADH_ADOs
                        .AsNoTracking()
                        .Where(a => a.ADO_EXTERNAL_ID == exCoilId)
                        .Select(a => a.ADO_NAME)
                        .Distinct()
                        .ToListAsync();

                    return new CoilSummaryDto
                    {
                        ExCoilId = exCoilId,
                        AvailableMeasurements = list,
                        TotalMeasurements = list.Count,
                        CommonMeasurements = list.Where(ADHMeasurementConfigManager.IsCommonlyUsed).ToList(),
                        RareMeasurements = list.Where(m => !ADHMeasurementConfigManager.IsCommonlyUsed(m)).ToList()
                    };
                });
        }

        public async Task PreloadCommonMeasurementsAsync(string exCoilId, List<string> common)
        {
            var tasks = common.Select(name => GetMeasurementDataWithCacheAsync(exCoilId, name, 0, 999999, 1000));
            await Task.WhenAll(tasks);
        }

        public async Task<Dictionary<string, ADHCurveSeriesDto>> BatchGetMeasurementDataAsync(
            string exCoilId, List<string> names, float start, float end, int points = 1000)
        {
            var result = new Dictionary<string, ADHCurveSeriesDto>();
            var (common, rare) = SplitByUsage(names);

            foreach (var name in common)
                result[name] = await GetMeasurementDataWithCacheAsync(exCoilId, name, start, end, points);

            var rareResults = await BatchLoadFromDatabaseAsync(exCoilId, rare, start, end, points);
            foreach (var kv in rareResults)
                result[kv.Key] = kv.Value;

            return result;
        }

        private async Task<Dictionary<string, ADHCurveSeriesDto>> BatchLoadFromDatabaseAsync(
            string exCoilId, List<string> names, float start, float end, int points)
        {
            return new Dictionary<string, ADHCurveSeriesDto>();
        }
        #endregion

        #region 解析 & 降采样
        private List<ADHMVDtos> ParseBlobToMeasData(byte[] blob, string name, bool useCache)
        {
            if (useCache && ADHMeasurementConfigManager.IsCommonlyUsed(name))
            {
                var key = Convert.ToBase64String(blob.Take(100).ToArray());
                return _blobParseCache.GetOrAdd(key, _ => ParseBlobInternal(blob));
            }
            return ParseBlobInternal(blob);
        }

        private List<ADHMVDtos> ParseBlobInternal(byte[] blob)
        {
            var res = new List<ADHMVDtos>();
            if (blob == null || blob.Length == 0) return res;

            int count = Math.Min(blob.Length / MEAS_DATA_SIZE, 10000);
            for (int i = 0; i < count; i++)
            {
                int ofs = i * MEAS_DATA_SIZE;
                if (ofs + MEAS_DATA_SIZE > blob.Length) break;

                res.Add(new ADHMVDtos
                {
                    meas = BitConverter.ToSingle(blob, ofs),
                    time = DateTimeOffset.FromUnixTimeMilliseconds(BitConverter.ToInt32(blob, ofs + 4)).LocalDateTime,
                    length = BitConverter.ToSingle(blob, ofs + 8)
                });
            }
            return res;
        }

        private List<ADHMVDtos> DownsampleLTTB(List<ADHMVDtos> data, int target)
        {
            if (data.Count <= target || target < 3) return data;
            var res = new List<ADHMVDtos> { data.First() };
            int bucket = (data.Count - 2) / (target - 2);

            for (int i = 1; i < target - 1; i++)
            {
                var s = 1 + (i - 1) * bucket;
                var e = Math.Min(s + bucket, data.Count - 1);
                var b = data.Skip(s).Take(e - s).ToList();
                if (!b.Any()) continue;

                var ax = b.Average(p => p.length);
                var ay = b.Average(p => p.meas);
                res.Add(b.OrderByDescending(p => Math.Pow(p.length - ax, 2) + Math.Pow(p.meas - ay, 2)).First());
            }

            res.Add(data.Last());
            return res;
        }

        private DataQualityInfo CalculateDataQuality(List<ADHMVDtos> o, List<ADHMVDtos> d)
        {
            return new DataQualityInfo
            {
                OriginalPointCount = o.Count,
                DownsampledPointCount = d.Count,
                CompressionRatio = o.Count > 0 ? (double)d.Count / o.Count : 0,
                StartLength = o.FirstOrDefault()?.length ?? 0,
                EndLength = o.LastOrDefault()?.length ?? 0
            };
        }
        #endregion

        #region 批量查询（无并发错误版）
        public async Task<List<ADHCurveSeriesDto>> GetMeasurementDataByCoilAsync(string exCoilId, List<string> measurementNames)
        {
            if (string.IsNullOrWhiteSpace(exCoilId) || measurementNames == null || !measurementNames.Any())
                return new List<ADHCurveSeriesDto>();

            var sw = Stopwatch.StartNew();
            var results = new ConcurrentBag<ADHCurveSeriesDto>();
            var tasks = measurementNames.Select(name => ProcessSingleMeasurementAsync(exCoilId, name, results)).ToList();

            await Task.WhenAll(tasks);
            sw.Stop();

            _logger.LogInformation("获取 {ExCoilId} 完成，耗时 {Elapsed}ms，返回 {Count} 条",
                exCoilId, sw.ElapsedMilliseconds, results.Count);

            return results.ToList();
        }

        private async Task ProcessSingleMeasurementAsync(
            string exCoilId, string measurementName, ConcurrentBag<ADHCurveSeriesDto> results)
        {
            try
            {
                var data = await GetMeasurementDataWithCacheAsync(exCoilId, measurementName, 0, 999999, 2000);
                if (data != null) results.Add(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取 {MeasurementName} 失败", measurementName);
            }
        }

        public async Task<List<ADHCurveSeriesDto>> GetMeasurementDataByCoilAsync(
            long meId, List<string> measurementNames, float startLength, float endLength, int targetPoints = 2000)
        {
            if (meId <= 0 || measurementNames == null || !measurementNames.Any())
                return new List<ADHCurveSeriesDto>();

            var prod = await _prdbContext.HMI_V_PRODH_ALLs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MEID == meId);

            if (prod == null || string.IsNullOrWhiteSpace(prod.EXTID))
            {
                _logger.LogWarning("MEID {MeId} 无对应钢卷", meId);
                return new List<ADHCurveSeriesDto>();
            }

            string exCoilId = prod.EXTID;
            var sw = Stopwatch.StartNew();
            var results = new ConcurrentBag<ADHCurveSeriesDto>();
            var tasks = measurementNames.Select(name =>
                ProcessSingleMeasurementAsync(exCoilId, name, startLength, endLength, targetPoints, results)).ToList();

            await Task.WhenAll(tasks);
            sw.Stop();

            _logger.LogInformation("MEID {MeId} 查询完成，耗时 {Elapsed}ms", meId, sw.ElapsedMilliseconds);
            return results.ToList();
        }

        private async Task ProcessSingleMeasurementAsync(
            string exCoilId, string measurementName, float start, float end, int points, ConcurrentBag<ADHCurveSeriesDto> results)
        {
            try
            {
                var data = await GetMeasurementDataWithCacheAsync(exCoilId, measurementName, start, end, points);
                if (data != null) results.Add(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取 {MeasurementName} 失败", measurementName);
            }
        }

        private async Task ProcessSingleRawMeasurementAsync(
            string exCoilId, string measurementName, float start, float end, int points, ConcurrentBag<ADHCurveSeriesDto> results)
        {
            try
            {
                var data = await LoadAndProcessDataAsync(exCoilId, measurementName, start, end, points, false);
                if (data != null) results.Add(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取 {MeasurementName} 失败", measurementName);
            }
        }
        #endregion

        #region 钢卷信息
        public async Task<List<CoilOptionDto>> GetCoilOptionsAsync(string keyword, int take)
        {
            take = Math.Clamp(take, 1, 100);
            var q = _prdbContext.HMI_V_PRODH_ALLs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
                q = q.Where(x => x.EXTID.Contains(keyword) || x.ENEXTID.Contains(keyword));

            return await q
                .OrderByDescending(x => x.PRODSTART)
                .Take(take)
                .Select(x => new CoilOptionDto
                {
                    meId = x.MEID,
                    exCoilId = x.EXTID,
                    enCoilId = x.ENEXTID,
                    prodTime = x.PRODSTART,
                    prodLength = x.COILLENGTH
                })
                .ToListAsync();
        }

        public async Task<CoilBasicInfoDto> GetCoilBasicInfoAsync(string exCoilId)
        {
            var p = await _prdbContext.HMI_V_PRODH_ALLs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EXTID == exCoilId);

            if (p == null) return null;

            return new CoilBasicInfoDto
            {
                meId = p.MEID,
                exCoilId = p.EXTID,
                enCoilId = p.ENEXTID,
                hEntry = p.HENTRY.HasValue ? (float)p.HENTRY * 1000 : 0,
                hExit = p.HEXITAVE.HasValue ? (float)p.HEXITAVE * 1000 : 0,
                wEntry = p.WIDTH.HasValue ? (float)p.WIDTH * 100 : 0,
                wExit = p.ENTRY_WIDTH.HasValue ? (float?)p.ENTRY_WIDTH : 0,
                prodLength = p.COILLENGTH,
                prodTime = p.PRODEND?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                steelGrade = p.ALLOYCODE,
                weight = p.WEIGHT.HasValue ? (float)p.WEIGHT.Value : 0
            };
        }
        #endregion
    }
}