using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Domain.Entities;
using DCS_WebHMI.Domain.RollReport;
using DCS_WebHMI.EntityFrameworkCore.PRDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NetTopologySuite.Index.HPRtree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace  DCS_WebHMI.Domain.DisturbanceRepository
{
    public class DisturbanceRepository : IDisturbanceRepository
    {
        private readonly PRDBContext _context;
        private readonly ILogger<DisturbanceRepository> _logger;

        public DisturbanceRepository(
               PRDBContext context,
               ILogger<DisturbanceRepository> logger)  // 这里必须加泛型
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<PagedResult<DisturbanceDtos>> GetDisturbancePagedAsync(
            DateTime startTime,
            DateTime endTime,
            string areaId = null,
            string Crew = null,
            string reason = null,
            int pageIndex = 0,
            int pageSize = 30)
        {
            try
            {
                //await _logger.LogInfoAsync($"查询停机记录: Start={startTime:yyyy-MM-dd}, End={endTime:yyyy-MM-dd}, Area={areaId}, Crew={Crew}, Reason={reason}");

                var query = _context.DISTURBANCEs.AsNoTracking()
                    .Where(d => d.DISTBEG >= startTime && d.DISTBEG <= endTime);

                // 添加筛选条件
                if (!string.IsNullOrWhiteSpace(areaId))
                {
                    query = query.Where(d => d.PLANTTYPE == areaId);
                }


                if (!string.IsNullOrWhiteSpace(Crew))
                    query = query.Where(d => d.CREWID == Crew);

                if (!string.IsNullOrWhiteSpace(reason))
                    query = query.Where(d => d.REASON == reason);

                // 获取总数
                var totalCount = await query.CountAsync();
               // await _logger.LogDebugAsync($"查询到停机记录总数: {totalCount}");

                // 分页查询
                var items = await query
                    .OrderByDescending(d => d.DISTBEG)
                    .Skip(pageIndex * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                // 转换为DataTable
                // var table = ToDataTable(data);

               // await _logger.LogInfoAsync($"分页查询完成: PageIndex={pageIndex}, PageSize={pageSize}, ReturnedRows={items.Count}");

                return new PagedResult<DisturbanceDtos>
                {
                    totalCount = totalCount,
                    pageIndex = pageIndex,
                    pageSize = pageSize,
                    items = items.Select(d => new DisturbanceDtos
                    {
                        DISTNO = d.DISTNO,
                        STATUS = d.STATUS,
                        PLANTTYPE = d.PLANTTYPE,
                        ARCHIVE = d.ARCHIVE,
                        AREAID = d.AREAID,
                        BEGINID = d.BEGINID,
                        CONTEXTID = d.CONTEXTID,
                        CREWID = d.CREWID,
                        DISTBEG = d.DISTBEG,
                        DISTEND = d.DISTEND,
                        ENDID = d.ENDID,
                        INITIATORID = d.INITIATORID,
                        REASON = d.REASON,
                        REMARK = d.REMARK,
                        SHIFTNO = d.SHIFTNO,
                        TOC = d.TOC,
                        TOM = d.TOM,
                        MOP = d.MOP,
                        STARTSTATUS = d.STARTSTATUS,
                        ENDSTATUS = d.ENDSTATUS,
                        HOTCOILID = d.HOTCOILID
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                //await _logger.LogErrorAsync($"查询停机记录失败", ex);
                throw;
            }
        }

        public async Task<List<DisturbanceDtos>> GetDisturbanceAsync(
            DateTime startTime,
            DateTime endTime,
            int? areaId = null,
            short? shiftNo = null,
            string reason = null)
        {
            try
            {
                //await _logger.LogInfoAsync($"查询导出数据: Start={startTime:yyyy-MM-dd}, End={endTime:yyyy-MM-dd}");

                var query = _context.DISTURBANCEs.AsNoTracking()
                    .Where(d => d.DISTBEG >= startTime && d.DISTBEG <= endTime);

                if (areaId.HasValue)
                    query = query.Where(d => d.AREAID == areaId.Value);

                if (shiftNo.HasValue)
                    query = query.Where(d => d.SHIFTNO == shiftNo.Value);

                if (!string.IsNullOrWhiteSpace(reason))
                    query = query.Where(d => d.REASON.Contains(reason));

                var data = await query
                    .OrderByDescending(d => d.DISTBEG)
                    .ToListAsync();

                // await _logger.LogInfoAsync($"导出数据查询完成: TotalRows={data.Count}");

                return data.Select(d => new DisturbanceDtos
                {
                    DISTNO = d.DISTNO,
                    STATUS = d.STATUS,
                    PLANTTYPE = d.PLANTTYPE,
                    ARCHIVE = d.ARCHIVE,
                    AREAID = d.AREAID,
                    BEGINID = d.BEGINID,
                    CONTEXTID = d.CONTEXTID,
                    CREWID = d.CREWID,
                    DISTBEG = d.DISTBEG,
                    DISTEND = d.DISTEND,
                    ENDID = d.ENDID,
                    INITIATORID = d.INITIATORID,
                    REASON = d.REASON,
                    REMARK = d.REMARK,
                    SHIFTNO = d.SHIFTNO,
                    TOC = d.TOC,
                    TOM = d.TOM,
                    MOP = d.MOP,
                    STARTSTATUS = d.STARTSTATUS,
                    ENDSTATUS = d.ENDSTATUS,
                    HOTCOILID = d.HOTCOILID
                }).ToList();
            }
            catch (Exception ex)
            {
                //await _logger.LogErrorAsync($"查询导出数据失败", ex);
                throw;
            }
        }


    }
}
