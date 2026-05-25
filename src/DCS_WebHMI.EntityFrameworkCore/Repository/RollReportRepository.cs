 
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Domain.RollReport;
using DCS_WebHMI.EntityFrameworkCore.PRDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace DCS_WebHMI.Domain.RollReport
{
    public class RollReportRepository : IRollReportRepository
    {
        private readonly PRDBContext _ctx;

        public RollReportRepository(PRDBContext ctx)
        {
            _ctx = ctx;
        }

        // ---------------------------------------------------------------------
        // 分页查询 Roll 历史记录
        // ---------------------------------------------------------------------
        public async Task<PagedRollHistoryResult> GetRollHistoryPagedAsync(
            DateTime startTime,
            DateTime endTime,
            string rollId = null,
            int? standId = null,
            string rollPos = null,
            string rollType = null,
            int pageIndex = 0,
            int pageSize = 30,
            CancellationToken cancellationToken = default)
        {
            var query = _ctx.ROLLDATAHISTORies
                .AsNoTracking()
                .Where(r =>
                    r.ACTIONTIME >= startTime &&
                    r.ACTIONTIME <= endTime);

            if (!string.IsNullOrWhiteSpace(rollId))
                query = query.Where(r => r.ROLLID.Contains(rollId));

            if (standId.HasValue)
                query = query.Where(r => r.STANDID == standId.Value);

            if (!string.IsNullOrWhiteSpace(rollPos))
                query = query.Where(r => r.ROLLPOS.Contains(rollPos));

            if (!string.IsNullOrWhiteSpace(rollType))
                query = query.Where(r => r.ROLLTYPE.Contains(rollType));

            // 统计总行数
            var totalCount = await query.CountAsync(cancellationToken);

            // 分页
            var entity = await query
                .OrderByDescending(r => r.ACTIONTIME)
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
             var items= entity.Select(entity => new RollDataHistoryDtos
                {
                    actionTime = entity.ACTIONTIME,
                    action = entity.ACTION,
                    rollId = entity.ROLLID,
                    diameter = entity.DIAMETER,
                    initTemp = entity.INITTEMP,
                    mMachine = entity.MMACHINE,
                    mosUser = entity.MOSUSER,
                    mProcess = entity.MPROCESS,
                    mSessionId = entity.MSESSIONID,
                    mTerminal = entity.MTERMINAL,
                    mUser = entity.MUSER,
                    newStat = entity.NEWSTAT,
                    oldStat = entity.OLDSTAT,
                    program = entity.PROGRAM,
                    rollClass = entity.ROLLCLASS,
                    rollPos = entity.ROLLPOS,
                    rollPropertyClass = entity.ROLLPROPERTYCLASS,
                    rollType = entity.ROLLTYPE,
                    rolledCoils = entity.ROLLEDCOILS,
                    rolledLength = entity.ROLLEDLENGTH,
                    rolledStrips = entity.ROLLEDSTRIPS,
                    rolledWeight = entity.ROLLEDWEIGHT,
                    rolledWeldSeams = entity.ROLLEDWELDSEAMS,
                    roughness = entity.ROUGHNESS,
                    shapeX1 = entity.SHAPEX1,
                    shapeX2 = entity.SHAPEX2,
                    shapeX3 = entity.SHAPEX3,
                    shimm = entity.SHIMM,
                    standId = entity.STANDID,
                    toc = entity.TOC,
                    tom = entity.TOM,
                    mop = entity.MOP
                }).ToList();

            return new PagedRollHistoryResult
            {
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize,
                Items = items
            };
        }

        // ---------------------------------------------------------------------
        // 获取 rollId 列表（distinct + limit）
        // ---------------------------------------------------------------------
        public async Task<List<string>> GetAllRollIdsAsync(
            string keyword,
            int take = 50)
        {
            take = Clamp(take, 1, 100);

            var query = _ctx.ROLLDATAHISTORies
                .AsNoTracking()
                .Where(r => r.ROLLID != null);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim().ToUpper();
                query = query.Where(r =>
                    r.ROLLID != null &&
                    (r.ROLLID.ToUpper().Contains(k) ||
                     r.ROLLID.ToUpper().StartsWith(k)));
            }

            return await query
                .Select(r => r.ROLLID)
                .Distinct()
                .OrderBy(id => id)
                .Take(take)
                .ToListAsync();
        }

        // ---------------------------------------------------------------------
        // 按月份查询历史记录
        // ---------------------------------------------------------------------
        public async Task<List<RollDataHistoryDtos>> GetHistoryForAllAsync(
            DateTime startTime,
            DateTime endTime,
            string rollId = null,
            int? standId = null,
            string rollPos = null,
            string rollType = null,
            //int pageIndex = 0,
            //int pageSize = 30,
            CancellationToken cancellationToken = default)
        {
            //DateTime start = new DateTime(month.Year, month.Month, 1);
            //DateTime end = start.AddMonths(1);
            var query = _ctx.ROLLDATAHISTORies
                        .AsNoTracking()
                        .Where(r =>
                        r.ACTIONTIME >= startTime &&
                        r.ACTIONTIME <= endTime);

            if (!string.IsNullOrWhiteSpace(rollId))
                query = query.Where(r => r.ROLLID.Contains(rollId));

            if (standId.HasValue)
                query = query.Where(r => r.STANDID == standId.Value);

            if (!string.IsNullOrWhiteSpace(rollPos))
                query = query.Where(r => r.ROLLPOS.Contains(rollPos));

            if (!string.IsNullOrWhiteSpace(rollType))
                query = query.Where(r => r.ROLLTYPE.Contains(rollType));





            //var rollDataHistories = _ctx.ROLLDATAHISTORies
            //    .AsNoTracking()
            //    .Where(r => r.ACTIONTIME >= start && r.ACTIONTIME < end)
            //    .OrderBy(r => r.ACTIONTIME)
            //    .ToListAsync    var query = _ctx.ROLLDATAHISTORIes
            var entity = await query
                           .OrderByDescending(r => r.ACTIONTIME)
                           .ToListAsync(cancellationToken);
            var  items = entity.Select(entity => new RollDataHistoryDtos
                {

                actionTime = entity.ACTIONTIME,
                action = entity.ACTION,
                rollId = entity.ROLLID,
                diameter = entity.DIAMETER,
                initTemp = entity.INITTEMP,
                mMachine = entity.MMACHINE,
                mosUser = entity.MOSUSER,
                mProcess = entity.MPROCESS,
                mSessionId = entity.MSESSIONID,
                mTerminal = entity.MTERMINAL,
                mUser = entity.MUSER,
                newStat = entity.NEWSTAT,
                oldStat = entity.OLDSTAT,
                program = entity.PROGRAM,
                rollClass = entity.ROLLCLASS,
                rollPos = entity.ROLLPOS,
                rollPropertyClass = entity.ROLLPROPERTYCLASS,
                rollType = entity.ROLLTYPE,
                rolledCoils = entity.ROLLEDCOILS,
                rolledLength = entity.ROLLEDLENGTH,
                rolledStrips = entity.ROLLEDSTRIPS,
                rolledWeight = entity.ROLLEDWEIGHT,
                rolledWeldSeams = entity.ROLLEDWELDSEAMS,
                roughness = entity.ROUGHNESS,
                shapeX1 = entity.SHAPEX1,
                shapeX2 = entity.SHAPEX2,
                shapeX3 = entity.SHAPEX3,
                shimm = entity.SHIMM,
                standId = entity.STANDID,
                toc = entity.TOC,
                tom = entity.TOM,
                mop = entity.MOP
            }).ToList();

            return items;


        }

        // ---------------------------------------------------------------------
        // 实用函数
        // ---------------------------------------------------------------------
        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
