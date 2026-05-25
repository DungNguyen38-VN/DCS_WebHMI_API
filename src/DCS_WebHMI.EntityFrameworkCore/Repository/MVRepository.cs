using DCS_WebHMI.MV;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.EntityFrameworkCore;
using DCS_WebHMI.EntityFrameworkCore.PRDB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using DCS_WebHMI.Domain.MV;
using DCS_WebHMI.Domain.Entities;
namespace DCS_WebHMI.Domain.MV
{
    public class MVRepository : IMVRepository, ITransientDependency
    {
        private readonly PRDBContext _db;

        // accessor 缓存 POS_IND# / MV_IND#
        private readonly Dictionary<int, (Func<MVSPRODUCTIONVALUE, float?> Pos, Func<MVSPRODUCTIONVALUE, float?> Val)>
            _accessorCache = new();

        private const int MinIndex = 0;
        private const int MaxIndex = 100;

        public MVRepository(PRDBContext db)
        {
            _db = db;
        }

        #region ---------- 钢卷下拉查询 ----------

        public async Task<List<CoilOptionDto>> GetCoilOptionsAsync(string keyword, int take)
        {
            take = Math.Clamp(take, 1, 100);

            var query = _db.MVSPRODUCTIONs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    x.EXCOILID.Contains(keyword) ||
                    x.ENCOILID.Contains(keyword)
                );
            }

            return await query
                .OrderByDescending(x => x.PRODTIME)
                .Take(take)
                .Select(x => new CoilOptionDto
                {
                    meId = x.MEID,
                    exCoilId = x.EXCOILID,
                    enCoilId = x.ENCOILID,
                    prodTime = x.PRODTIME,
                    prodLength = x.PRODLENGTH
                })
                .ToListAsync();
        }

        #endregion

        #region ---------- 钢卷基本信息 ----------

        public async Task<CoilBasicInfoDto> GetCoilBasicInfoAsync(string exCoilId)
        {
            var meId = await GetCoilMeIdAsync(exCoilId);

            if (meId <= 0)
                return null;

            var p = await _db.MVSPRODUCTIONs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MEID == meId);

            if (p == null)
                return null;

            return new CoilBasicInfoDto
            {
                meId = p.MEID,
                exCoilId = p.EXCOILID,
                enCoilId = p.ENCOILID,
                hEntry = (float?)p.HENTRY * 1000f,
                hExit = (float?)p.HEXIT * 1000f,
                wEntry = (float?)p.WENTRY * 100f,
                wExit = (float?)p.WEXIT,
                prodLength = p.PRODLENGTH,
                prodTime = p.PRODTIME?.ToString("yyyy-MM-dd HH:mm:ss"),
                steelGrade = "",
                weight = 0
            };
        }

        #endregion

        #region ---------- Measurement Options ----------

        public async Task<List<MeasurementOptionDto>> GetMeasurementOptionsAsync(bool onlyActive)
        {
            var query = _db.MVSCONFIGs.AsNoTracking();

            if (onlyActive)
                query = query.Where(x => x.ISACTIVE == 1);

            var raw = await query
                .OrderBy(x => x.REQID)
                .Select(x => new MeasurementOptionDto
                {
                    reqId = x.REQID ?? 0,
                    MVName = x.REQNAME,
                    locationCode = x.REQISTCM ?? 0,
                    isActive = (x.ISACTIVE ?? 0) == 1,
                    index = (x.REQID ?? 0) % 1000 - 1,
                    isSelected = false
                })
                .ToListAsync();

            // 过滤掉异常 index
            return raw.Where(m => m.index >= MinIndex && m.index <= MaxIndex).ToList();
        }

        #endregion

        #region ---------- Index 扫描与 Accessor 构建 ----------

        /// <summary>
        /// 扫描 MVSPRODUCTIONVALUE 可用的 POS_IND# / MV_IND# 序号
        /// </summary>
        private static IReadOnlyCollection<int> ScanAvailableIndexes()
        {
            var names = typeof(MVSPRODUCTIONVALUE)
                .GetProperties()
                .Select(p => p.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var usable = new List<int>();

            for (int idx = MinIndex; idx <= MaxIndex; idx++)
            {
                if (names.Contains($"POS_IND{idx}") &&
                    names.Contains($"MV_IND{idx}"))
                {
                    usable.Add(idx);
                }
            }

            return usable;
        }

        private IReadOnlyCollection<int> _usableIndexes;

        private void EnsureUsableIndexes()
        {
            if (_usableIndexes == null)
                _usableIndexes = ScanAvailableIndexes();

            if (_usableIndexes.Count == 0)
                throw new InvalidOperationException("未发现任何可用的 POS_IND#/MV_IND# 列。");
        }

        /// <summary>
        /// 确保 Accessor 缓存已生成
        /// </summary>
        public async Task EnsureAccessorsAsync(IEnumerable<int> indexes)
        {
            EnsureUsableIndexes();

            foreach (var idx in indexes.Distinct())
            {
                if (idx < MinIndex || idx > MaxIndex)
                {
                    throw new ArgumentOutOfRangeException(nameof(idx),
                        $"曲线索引越界：{idx}，允许范围 [{MinIndex},{MaxIndex}]。");
                }

                if (!_usableIndexes.Contains(idx))
                {
                    throw new InvalidOperationException(
                        $"索引 {idx} 未发现列 POS_IND{idx}/MV_IND{idx}，请检查实体/数据库。");
                }

                if (_accessorCache.ContainsKey(idx))
                    continue;

                _accessorCache[idx] = BuildAccessorsStrict(idx);
            }

            await Task.CompletedTask;
        }

        /// <summary>
        /// 构建访问器（严格版，属性必须存在）
        /// </summary>
        private (Func<MVSPRODUCTIONVALUE, float?> Pos, Func<MVSPRODUCTIONVALUE, float?> Val)
            BuildAccessorsStrict(int idx)
        {
            var entityType = typeof(MVSPRODUCTIONVALUE);

            var posProp = entityType.GetProperty($"POS_IND{idx}");
            var valProp = entityType.GetProperty($"MV_IND{idx}");

            if (posProp == null || valProp == null)
            {
                throw new InvalidOperationException(
                    $"索引 {idx} 映射失败，列 POS_IND{idx} / MV_IND{idx} 不完整。");
            }

            var p = Expression.Parameter(typeof(MVSPRODUCTIONVALUE), "x");

            var posGetter = Expression.Lambda<Func<MVSPRODUCTIONVALUE, float?>>(
                Expression.Property(p, posProp), p).Compile();

            var valGetter = Expression.Lambda<Func<MVSPRODUCTIONVALUE, float?>>(
                Expression.Property(p, valProp), p).Compile();

            return (posGetter, valGetter);
        }

        #endregion


        #region ---------- SeriesMap 构建 ----------

        /// <summary>
        /// 从配置构建 Series（REQID → CurveSeriesDto）
        /// </summary>
        private Dictionary<int, CurveSeriesDto> BuildSeriesMap(IEnumerable<dynamic> cfgs)
        {
            var map = new Dictionary<int, CurveSeriesDto>();

            foreach (var c in cfgs)
            {
                int reqId = (int)c.REQID;
                int idx = reqId % 1000 - 1;

                if (idx < MinIndex || idx > MaxIndex)
                    continue;

                map[reqId] = new CurveSeriesDto
                {
                    reqId = reqId,
                    MVname = (string)c.REQNAME,
                    index = idx,
                    unit = "",
                    points = new List<CurvePointDto>()
                };
            }

            return map;
        }

        #endregion

        #region ---------- 点填充（FillSeriesPoints 等） ----------

        /// <summary>
        /// 经典填充：X=pos, Y=value
        /// </summary>
        private void FillSeriesPoints(
            IDictionary<int, CurveSeriesDto> seriesMap,
            IEnumerable<MVSPRODUCTIONVALUE> rows)
        {
            foreach (var row in rows)
            {
                foreach (var kv in seriesMap)
                {
                    var s = kv.Value;

                    if (!_accessorCache.TryGetValue(s.index, out var acc))
                        throw new InvalidOperationException($"访问器未构建：index={s.index}");

                    var pos = acc.Pos(row);
                    var val = acc.Val(row);

                    if (pos.HasValue && val.HasValue)
                    {
                        s.points.Add(new CurvePointDto
                        {
                            recid = row.RECID,
                            x = pos.Value,
                            y = val.Value
                        });
                    }
                }
            }
        }


        /// <summary>
        /// Index 模式：X = RECID，Y = value
        /// （GetMeasurementSeriesRange 原始版本使用）
        /// </summary>
        private void FillIndexSeriesPoints(
            IDictionary<int, CurveSeriesDto> seriesMap,
            IEnumerable<MVSPRODUCTIONVALUE> rows)
        {
            foreach (var row in rows)
            {
                foreach (var kv in seriesMap)
                {
                    var s = kv.Value;

                    if (!_accessorCache.TryGetValue(s.index, out var acc))
                        continue;

                    var val = acc.Val(row);

                    if (val.HasValue)
                    {
                        s.points.Add(new CurvePointDto
                        {
                            recid = row.RECID,
                            x = row.RECID,
                            y = val.Value
                        });
                    }
                }
            }
        }


        /// <summary>
        /// 按 Position 范围过滤
        /// </summary>
        private void FillSeriesPointsWithPositionRange(
            IDictionary<int, CurveSeriesDto> seriesMap,
            List<MVSPRODUCTIONVALUE> rows,
            float startPos,
            float endPos)
        {
            if (rows.Count == 0)
                return;

            var recIds = rows.Select(r => r.RECID).ToArray();

            foreach (var kv in seriesMap)
            {
                var s = kv.Value;

                if (!_accessorCache.TryGetValue(s.index, out var acc))
                    continue;

                var posGetter = acc.Pos;
                var valGetter = acc.Val;

                int left = LowerBound(recIds, s.startRecId);
                int right = UpperBound(recIds, s.endRecId);

                if (left > right)
                    continue;

                for (int i = left; i <= right; i++)
                {
                    var row = rows[i];

                    var pos = posGetter(row);
                    var val = valGetter(row);

                    if (pos.HasValue && val.HasValue)
                    {
                        float p = pos.Value;

                        if (p >= startPos && p <= endPos)
                        {
                            s.points.Add(new CurvePointDto
                            {
                                recid = row.RECID,
                                x = p,
                                y = val.Value
                            });
                        }
                    }
                }
            }
        }

        #endregion


        #region ---------- 二分查找 ----------

        /// <summary>
        /// 返回数组中第一个 >= key 的位置
        /// </summary>
        private static int LowerBound(int[] a, int key)
        {
            int lo = 0, hi = a.Length - 1, ans = a.Length;

            while (lo <= hi)
            {
                int mid = (lo + hi) >> 1;

                if (a[mid] >= key)
                {
                    ans = mid;
                    hi = mid - 1;
                }
                else
                {
                    lo = mid + 1;
                }
            }

            return ans;
        }

        /// <summary>
        /// 返回数组中最后一个 <= key 的位置
        /// </summary>
        private static int UpperBound(int[] a, int key)
        {
            int lo = 0, hi = a.Length - 1, ans = -1;

            while (lo <= hi)
            {
                int mid = (lo + hi) >> 1;

                if (a[mid] <= key)
                {
                    ans = mid;
                    lo = mid + 1;
                }
                else
                {
                    hi = mid - 1;
                }
            }

            return ans;
        }

        #endregion


        #region ---------- 按距离（二分搜索）单曲线 ----------

        public async Task<long> FindRecIdByDistanceAsync(
            long meId,
            CurveSeriesDto series,
            decimal distance,
            bool start)
        {
            if (series == null)
                return 0;

            var first = await _db.MVSPRODUCTIONVALUEs
                .AsNoTracking()
                .Where(v => v.MEID == meId)
                .OrderBy(v => v.RECID)
                .Select(v => v.RECID)
                .FirstOrDefaultAsync();

            var last = await _db.MVSPRODUCTIONVALUEs
                .AsNoTracking()
                .Where(v => v.MEID == meId)
                .OrderByDescending(v => v.RECID)
                .Select(v => v.RECID)
                .FirstOrDefaultAsync();

            if (first == 0 && last == 0)
            {
                if (start) series.startRecId = 0;
                else series.endRecId = 0;
                return 0;
            }

            var posGetter = _accessorCache[series.index].Pos;

            int lo = first, hi = last, mid;
            int  candidate = lo;

            while (lo <= hi)
            {
                mid = lo + (hi - lo) / 2;

                var row = await _db.MVSPRODUCTIONVALUEs
                    .AsNoTracking()
                    .Where(v => v.MEID == meId && v.RECID >= mid)
                    .OrderBy(v => v.RECID)
                    .FirstOrDefaultAsync();

                if (row == null)
                    break;

                var posObj = posGetter(row);
                decimal d = posObj.HasValue ? (decimal)posObj.Value : 0m;

                if (d < distance)
                {
                    lo = row.RECID + 1;
                }
                else
                {
                    candidate = row.RECID;
                    hi = row.RECID - 1;
                }
            }

            candidate = Math.Clamp(candidate, first, last);

            if (start) series.startRecId = candidate;
            else series.endRecId = candidate;

            return candidate;
        }

        #endregion

        #region ---------- 全量曲线查询 ----------

        public async Task<List<CurveSeriesDto>> GetMeasurementSeriesAsync(
            string exCoilId,
            IEnumerable<string> reqNames)
        {
            if (reqNames == null)
                return new List<CurveSeriesDto>();

            long meId = await GetCoilMeIdAsync(exCoilId);
            if (meId <= 0)
                return new List<CurveSeriesDto>();

            var reqSet = reqNames.ToHashSet();
            var cfgs = await _db.MVSCONFIGs
                .AsNoTracking()
                .Where(c => c.REQNAME != null && reqSet.Contains(c.REQNAME))
                .Select(c => new { c.REQID, c.REQNAME })
                .ToListAsync();

            var seriesMap = BuildSeriesMap(cfgs);

            if (seriesMap.Count == 0)
                return new List<CurveSeriesDto>();

            var rows = await _db.MVSPRODUCTIONVALUEs
                .AsNoTracking()
                .Where(v => v.MEID == meId)
                .OrderBy(v => v.RECID)
                .ToListAsync();

            await EnsureAccessorsAsync(seriesMap.Values.Select(s => s.index));

            FillSeriesPoints(seriesMap, rows);

            return seriesMap.Values.ToList();
        }

        #endregion


        #region ---------- Segment 查询 skip/take ----------

        public async Task<List<CurveSeriesDto>> GetMeasurementSeriesSegmentAsync(
            string exCoilId,
            IEnumerable<string> reqNames,
            int skip,
            int take)
        {
            if (reqNames == null)
                return new List<CurveSeriesDto>();

            long meId = await GetCoilMeIdAsync(exCoilId);
            if (meId <= 0)
                return new List<CurveSeriesDto>();

            skip = Math.Max(0, skip);
            take = (take <= 0 ? 500 : take);

            var reqSet = reqNames.ToHashSet();

            var cfgs = await _db.MVSCONFIGs
                .AsNoTracking()
                .Where(c => c.REQNAME != null && reqSet.Contains(c.REQNAME))
                .Select(c => new { c.REQID, c.REQNAME })
                .ToListAsync();

            var seriesMap = BuildSeriesMap(cfgs);

            if (seriesMap.Count == 0)
                return new List<CurveSeriesDto>();

            var rows = await _db.MVSPRODUCTIONVALUEs
                .AsNoTracking()
                .Where(v => v.MEID == meId)
                .OrderBy(v => v.RECID)
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            await EnsureAccessorsAsync(seriesMap.Values.Select(s => s.index));

            FillSeriesPoints(seriesMap, rows);

            return seriesMap.Values.ToList();
        }

        #endregion


        #region ---------- RECID 范围查询 ----------

        public async Task<List<CurveSeriesDto>> GetMeasurementSeriesRangeAsync(
            string exCoilId,
            IEnumerable<string> reqNames,
            int startRecId,
            int endRecId)
        {
            if (reqNames == null)
                return new List<CurveSeriesDto>();

            long meId = await GetCoilMeIdAsync(exCoilId);
            if (meId <= 0)
                return new List<CurveSeriesDto>();

            if (endRecId < startRecId)
                (startRecId, endRecId) = (endRecId, startRecId);

            var reqSet = reqNames.ToHashSet();

            var cfgs = await _db.MVSCONFIGs
                .AsNoTracking()
                .Where(c => c.REQNAME != null && reqSet.Contains(c.REQNAME))
                .Select(c => new { c.REQID, c.REQNAME })
                .ToListAsync();

            var seriesMap = BuildSeriesMap(cfgs);

            if (seriesMap.Count == 0)
                return new List<CurveSeriesDto>();

            var rows = await _db.MVSPRODUCTIONVALUEs
                .AsNoTracking()
                .Where(v =>
                    v.MEID == meId &&
                    v.RECID >= startRecId &&
                    v.RECID <= endRecId)
                .OrderBy(v => v.RECID)
                .ToListAsync();

            await EnsureAccessorsAsync(seriesMap.Values.Select(s => s.index));

            // 原版有两种：FillSeriesPoints / FillIndexSeriesPoints
            // ABP 重构沿用 Index 版本逻辑
            FillIndexSeriesPoints(seriesMap, rows);

            return seriesMap.Values.ToList();
        }

        #endregion


        #region ---------- Distance Range 查询（位置区间） ----------

        public async Task<List<CurveSeriesDto>> GetMeasurementSeriesDistanceRangeAsync(
            long meId,
            string[] reqNames,
            int baseIndex,
            decimal startDistance,
            decimal endDistance,
            bool posSelect)
        {
            if (reqNames == null)
                return new List<CurveSeriesDto>();

            if (endDistance < startDistance)
                (startDistance, endDistance) = (endDistance, startDistance);

            var reqSet = reqNames.ToHashSet();

            var cfgs = await _db.MVSCONFIGs
                .AsNoTracking()
                .Where(c => c.REQNAME != null && reqSet.Contains(c.REQNAME))
                .Select(c => new { c.REQID, c.REQNAME })
                .ToListAsync();

            var seriesMap = BuildSeriesMap(cfgs);

            if (seriesMap.Count == 0)
                return new List<CurveSeriesDto>();

            // 1) 对每条曲线寻找 startRecId
            await FindRecIdsByDistanceAsync(meId, seriesMap, startDistance, start: true);

            // 2) 对每条曲线寻找 endRecId
            await FindRecIdsByDistanceAsync(meId, seriesMap, endDistance, start: false);

            // 3) 修正区间
            NormalizeSeriesRecRange(seriesMap);

            int globalStart = seriesMap.Values.Min(s => s.startRecId);
            int globalEnd = seriesMap.Values.Max(s => s.endRecId);

            if (globalEnd < globalStart)
                return seriesMap.Values.ToList();

            var rows = await _db.MVSPRODUCTIONVALUEs
                .AsNoTracking()
                .Where(v =>
                    v.MEID == meId &&
                    v.RECID >= globalStart &&
                    v.RECID <= globalEnd)
                .OrderBy(v => v.RECID)
                .ToListAsync();

            if (rows.Count == 0)
                return seriesMap.Values.ToList();

            await EnsureAccessorsAsync(seriesMap.Values.Select(s => s.index));

            foreach (var s in seriesMap.Values)
                s.points.Clear();

            FillSeriesPointsWithPositionRange(
                seriesMap,
                rows,
                (float)startDistance,
                (float)endDistance);

            return seriesMap.Values.ToList();
        }

        #endregion


        #region ---------- 多曲线距离区间（二分查找） ----------

        public async Task<Dictionary<int, int>> FindRecIdsByDistanceAsync(
            long meId,
            Dictionary<int, CurveSeriesDto> seriesMap,
            decimal distance,
            bool start)
        {
            var result = new Dictionary<int, int>();

            if (seriesMap.Count == 0)
                return result;

            var first = await _db.MVSPRODUCTIONVALUEs
                .AsNoTracking()
                .Where(v => v.MEID == meId)
                .OrderBy(v => v.RECID)
                .Select(v => v.RECID)
                .FirstOrDefaultAsync();

            var last = await _db.MVSPRODUCTIONVALUEs
                .AsNoTracking()
                .Where(v => v.MEID == meId)
                .OrderByDescending(v => v.RECID)
                .Select(v => v.RECID)
                .FirstOrDefaultAsync();

            if (first == 0 && last == 0)
            {
                foreach (var kv in seriesMap)
                {
                    if (start) kv.Value.startRecId = 0;
                    else kv.Value.endRecId = 0;

                    result[kv.Key] = 0;
                }
                return result;
            }

            await EnsureAccessorsAsync(seriesMap.Values.Select(s => s.index));

            foreach (var kv in seriesMap)
            {
                int key = kv.Key;
                var s = kv.Value;

                var acc = _accessorCache[s.index];

                // 从最大 RecId 开始的二分搜索
                int lo = first, hi = last, mid;
                int candidate = lo;

                while (lo <= hi)
                {
                    mid = lo + (hi - lo) / 2;

                    var row = await _db.MVSPRODUCTIONVALUEs
                        .AsNoTracking()
                        .Where(v =>
                            v.MEID == meId &&
                            v.RECID >= mid)
                        .OrderBy(v => v.RECID)
                        .FirstOrDefaultAsync();

                    if (row == null)
                        break;

                    var posObj = acc.Pos(row);
                    decimal d = posObj.HasValue ? (decimal)posObj.Value : 0m;

                    if (d < distance)
                    {
                        lo = row.RECID + 1;
                    }
                    else
                    {
                        candidate = row.RECID;
                        hi = row.RECID - 1;
                    }
                }

                candidate = Math.Clamp(candidate, first, last);

                if (start) s.startRecId = candidate;
                else s.endRecId = candidate;

                result[key] = candidate;
            }

            return result;
        }

        #endregion


        #region ---------- 区间修正 ----------

        public static void NormalizeSeriesRecRange(
            Dictionary<int, CurveSeriesDto> seriesMap)
        {
            foreach (var kv in seriesMap)
            {
                var s = kv.Value;

                if (s.startRecId > s.endRecId)
                {
                    int tmp = s.startRecId;
                    s.startRecId = s.endRecId;
                    s.endRecId = tmp;
                }
            }
        }

        #endregion

        #region ---------- 根据钢卷号获取 MEID ----------

        public async Task<long> GetCoilMeIdAsync(string exCoilId)
        {
            if (string.IsNullOrWhiteSpace(exCoilId))
                return 0;

            var meId = await _db.MVSPRODUCTIONs
                .AsNoTracking()
                .Where(v => v.EXCOILID == exCoilId)
                .Select(v => v.MEID)
                .FirstOrDefaultAsync();

            return meId;
        }

        #endregion
    }
}