using DCS_WebHMI.Domain.Defect;
using DCS_WebHMI.EntityFrameworkCore.PRDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
namespace DCS_WebHMI.Domain.Defect
{
    public class DefectRepository : IDefectRepository, ITransientDependency
    {
        private readonly PRDBContext _ctx;
        private readonly ILogger<DefectRepository> _logger;

        public DefectRepository(
            PRDBContext ctx,
            ILogger<DefectRepository> logger)
        {
            _ctx = ctx;
            _logger = logger;
        }

        public async Task<PagedResult<DefectDto>> GetDefectsAsync(DefectQuery query)
        {
            var q = _ctx.REPORT_DEFECTs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(query.coil))
            {
                var k = query.coil.Trim();
                q = q.Where(d => d.COLDCOIL.Contains(k));
            }

            if (query.startTime.HasValue)
                q = q.Where(d => d.TOM >= query.startTime.Value);

            if (query.endTime.HasValue)
                q = q.Where(d => d.TOM <= query.endTime.Value);

            q = q.OrderByDescending(d => d.TOM)
                 .ThenByDescending(d => d.MEID);

            var total = await q.CountAsync();
            var list = await q.Skip((query.pageIndex - 1) * query.pageSize)
                              .Take(query.pageSize)
                              .Select(d => new DefectDto
                              {
                                  coldCoil = d.COLDCOIL,
                                  meid = d.MEID,
                                  mesid = d.MESID,
                                  sid = d.SID,
                                  source = d.SOURCE,
                                  action = d.ACTION,
                                  defClass = d.DEFCLASS,
                                  defCreator = d.DEFCREATOR,
                                  defEnd = d.DEFEND,
                                  defLock = d.DEFLOCK,
                                  defSide = d.DEFSIDE,
                                  defStart = d.DEFSTART,
                                  defType = d.DEFTYPE,
                                  defectText = d.DEFECTTEXT,
                                  intensity = d.INTENSITY,
                                  intensityVal = d.INTENSITYVAL,
                                  matLock = d.MATLOCK,
                                  track = d.TRACK,
                                  length = d.LENGTH,
                                  tom = d.TOM
                              })
                               .ToListAsync();
            return new PagedResult<DefectDto>
            {
                totalCount = total,
                pageIndex = query.pageIndex,
                pageSize = query.pageSize,
                items = list
            };
        }

        public async Task<IList<DefectDto>> GetDefectsByCoilAsync(string coil, DateTime? start, DateTime? end)
        {
            var q = _ctx.REPORT_DEFECTs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(coil))
                q = q.Where(d => d.COLDCOIL == coil);

            if (start.HasValue)
                q = q.Where(d => d.TOM >= start.Value);

            if (end.HasValue)
                q = q.Where(d => d.TOM <= end.Value);

            return await q.OrderBy(d => d.DEFSTART ?? 0)
                          .Select(d => new DefectDto
                          {
                              coldCoil = d.COLDCOIL,
                              meid = d.MEID,
                              mesid = d.MESID,
                              sid = d.SID,
                              defClass = d.DEFCLASS,
                              defStart = d.DEFSTART,
                              defEnd = d.DEFEND,
                              defType = d.DEFTYPE,
                              defSide = d.DEFSIDE,
                              length = d.LENGTH,
                              tom = d.TOM
                          })
                          .ToListAsync();
        }

        public async Task<IList<string>> GetRecentCoilOptionsAsync(string keyword, int take)
        {
            var q = _ctx.REPORT_DEFECTs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim();
                q = q.Where(d => d.COLDCOIL.Contains(k));
            }

            return await q.OrderByDescending(d => d.TOM)
                          .Select(d => d.COLDCOIL)
                          .Distinct()
                          .Take(Math.Max(10, take))
                          .ToListAsync();
        }
    }
}