using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Dashboard;
using DCS_WebHMI.Domain.Result;
using DCS_WebHMI.EntityFrameworkCore.PRDB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Domain.Dashboard
{
    public class DashboardRepository : IDashboardRepository ,ITransientDependency
    {
        private readonly PRDBContext _ctx;

        public DashboardRepository(PRDBContext ctx)
        {
            _ctx = ctx;
        }

        // ---------------------------------------------------------------------
        // Daily Production
        // ---------------------------------------------------------------------
        public async Task<List<DailyProductionResult>> GetDailyProductionAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default)
        {
            var query = _ctx.HMI_V_PRODH_ALLs
                .AsNoTracking()
                .Where(x =>
                    x.PRODEND.HasValue &&
                    x.PRODEND.Value.Date >= start.Date &&
                    x.PRODEND.Value.Date <= end.Date);

            var groups = await query
                .GroupBy(x => x.PRODEND.Value.Date)
                .Select(g => new DailyProductionResult
                {
                    Day = g.Key,
                    TotalWeight = g.Sum(r => (decimal?)r.WEIGHT) ?? 0m,
                    TotalEntryWeight = g.Sum(r => (decimal?)r.ENTYR_WEIGHT) ?? 0m,
                    CoilCount = g.Count(),
                    YieldRate = (g.Sum(r => (decimal?)r.ENTYR_WEIGHT) ?? 0m) > 0
                        ? (g.Sum(r => (decimal?)r.WEIGHT) ?? 0m) /
                          (g.Sum(r => (decimal?)r.ENTYR_WEIGHT) ?? 0m)
                        : 0m
                })
                .OrderBy(x => x.Day)
                .ToListAsync(cancellationToken);

            return groups;
        }

        // ---------------------------------------------------------------------
        // Crew Statistics
        // ---------------------------------------------------------------------
        public async Task<List<CrewStatResult>> GetCrewStatsAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default)
        {
            var query = _ctx.HMI_V_PRODH_ALLs
                .AsNoTracking()
                .Where(x =>
                    x.PRODEND.HasValue &&
                    x.PRODEND.Value.Date >= start.Date &&
                    x.PRODEND.Value.Date <= end.Date);

            return await query
                .GroupBy(x => x.CREW)
                .Select(g => new CrewStatResult
                {
                    Crew = g.Key,
                    CoilCount = g.Count(),
                    TotalWeight = g.Sum(r => (decimal?)r.WEIGHT) ?? 0m,
                    YieldRate = (g.Sum(r => (decimal?)r.ENTYR_WEIGHT) ?? 0m) > 0
                        ? (float)((g.Sum(r => (decimal?)r.WEIGHT) ?? 0m) /
                                   (g.Sum(r => (decimal?)r.ENTYR_WEIGHT) ?? 0m))
                        : 0f
                })
                .OrderBy(x => x.Crew)
                .ToListAsync(cancellationToken);
        }

        // ---------------------------------------------------------------------
        // Steel Grade Pie
        // ---------------------------------------------------------------------
        public async Task<List<SteelGradePieResult>> GetSteelGradePieAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default)
        {
            var query = _ctx.HMI_V_PRODH_ALLs
                .AsNoTracking()
                .Where(x =>
                    x.PRODEND.HasValue &&
                    x.PRODEND.Value.Date >= start.Date &&
                    x.PRODEND.Value.Date <= end.Date);

            return await query
                .GroupBy(x => x.ALLOYCODE)
                .Select(g => new SteelGradePieResult
                {
                    Grade = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToListAsync(cancellationToken);
        }

        // ---------------------------------------------------------------------
        // Area Downtime
        // ---------------------------------------------------------------------
        public async Task<List<AreaDowntimeResult>> GetAreaDowntimeAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default)
        {
            var query = _ctx.REPORT_DISTURBANCEs
                .AsNoTracking()
                .Where(x =>
                    x.DISTBEG .Date>= start.Date &&
                    x.DISTBEG.Date <= end.Date);

            return await query
                .GroupBy(x => x.AREA)
                .Select(g => new AreaDowntimeResult
                {
                    Area = g.Key,
                    TotalDuration = g.Sum(r => (decimal?)r.DISTDUR) ?? 0m
                })
                .OrderByDescending(x => x.TotalDuration)
                .ToListAsync(cancellationToken);
        }

        // ---------------------------------------------------------------------
        // Daily Defects
        // ---------------------------------------------------------------------
        public async Task<List<DailyDefectResult>> GetDailyDefectsAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default)
        {
            var query = _ctx.REPORT_DEFECTs
                .AsNoTracking()
                .Where(x =>
                    x.TOM.HasValue &&
                    x.TOM.Value.Date >= start.Date &&
                    x.TOM.Value.Date <= end.Date);

            return await query
                .GroupBy(x => x.TOM.Value.Date)
                .Select(g => new DailyDefectResult
                {
                    Day = g.Key,
                    DefectCount = g.Count(),
                    TotalLength = g.Sum(r => (float?)r.LENGTH) ?? 0f
                })
                .OrderBy(x => x.Day)
                .ToListAsync(cancellationToken);
        }

        // ---------------------------------------------------------------------
        // Daily Quality Rate
        // ---------------------------------------------------------------------
        public async Task<List<DailyQualityRateResult>> GetDailyQualityRateAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default)
        {
            var query = _ctx.HMI_V_PRODH_ALLs
                .AsNoTracking()
                .Where(x =>
                    x.PRODEND.HasValue &&
                    x.PRODEND.Value.Date >= start.Date &&
                    x.PRODEND.Value.Date <= end.Date);

            var rows = await query
                .Where(x =>
                    x.COILLENGTH.HasValue &&
                    x.COILLENGTH.Value > 0 &&
                    (x.HCLASSM_IND0 + x.HCLASSM_IND1 + x.HCLASSM_IND2 +
                     x.HCLASSM_IND3 + x.HCLASSM_IND4 + x.HCLASSM_IND5) != null)
                .GroupBy(x => x.PRODEND.Value.Date)
                .Select(g => new DailyQualityRateResult
                {
                    Day = g.Key,
                    AvgQualifiedRate =
                        (float)g.Average(r =>
                            (double)((r.HCLASSM_IND0 + r.HCLASSM_IND1 + r.HCLASSM_IND2 +
                                      r.HCLASSM_IND3 + r.HCLASSM_IND4 + r.HCLASSM_IND5)
                                      / r.COILLENGTH.Value))
                })
                .OrderBy(x => x.Day)
                .ToListAsync(cancellationToken);

            return rows;
        }

        // ---------------------------------------------------------------------
        // Coil Detail
        // ---------------------------------------------------------------------
        public async Task<CoilDetailResult> GetCoilDetailAsync(string exitId)
        {
            return await _ctx.HMI_V_PRODH_ALLs
                .AsNoTracking()
                .Where(x => x.EXTID == exitId)
                .OrderByDescending(x => x.PRODEND)
                .Select(x => new CoilDetailResult
                {
                    EXTID = x.EXTID,
                    PRODEND = x.PRODEND,
                    WEIGHT = x.WEIGHT,
                    ENTYR_WEIGHT = x.ENTYR_WEIGHT,
                    COILLENGTH = x.COILLENGTH,
                    HCLASSM_IND0 = x.HCLASSM_IND0,
                    HCLASSM_IND1 = x.HCLASSM_IND1,
                    HCLASSM_IND2 = x.HCLASSM_IND2,
                    HCLASSM_IND3 = x.HCLASSM_IND3,
                    HCLASSM_IND4 = x.HCLASSM_IND4,
                    HCLASSM_IND5 = x.HCLASSM_IND5,
                    CREW = x.CREW,
                    ALLOYCODE = x.ALLOYCODE
                })
                .FirstOrDefaultAsync();
        }
    }
}