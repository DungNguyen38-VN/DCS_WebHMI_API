
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Domain.Defect;
using DCS_WebHMI.Domain.MonthProduction;
using DCS_WebHMI.EntityFrameworkCore.PRDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace DCS_WebHMI.Domain.MonthProduction;

public class MonthProductionRepository:IMonthProductionRepository, ITransientDependency
{
    private readonly PRDBContext _ctx;
    private readonly ILogger<MonthProductionRepository> _logger;


    public  MonthProductionRepository(
    PRDBContext ctx,
    ILogger<MonthProductionRepository> logger)
    {
        _ctx = ctx;
        _logger = logger;
    }
    public async Task<MonthProductionSummary> GetMonthlySummaryAsync(
        DateTime start, DateTime end)
    {


        var q = _ctx.HMI_V_PRODH_ALLs
            .AsNoTracking()
            .Where(p => p.PRODEND >= start && p.PRODEND < end);

        return new MonthProductionSummary
        {
            TotalWeight = q.Sum(x => x.WEIGHT ?? 0),
            TotalCoils = await q.CountAsync(),
            TotalEntryWeight = q.Sum(x => x.ENTYR_WEIGHT ?? 0),
            CoilDetails = await q.OrderBy(x => x.PRODEND)
        .Select(x => new HmiProdhAllDto
        {
            Meid = x.MEID,
            extId = x.EXTID,
            enExtId = x.ENEXTID,
            orExtId = x.OREXTID,
            alloyCode = x.ALLOYCODE,
            weight = x.WEIGHT,
            prodStart = x.PRODSTART,
            prodEnd = x.PRODEND,
            duration = x.DURATION,
            trimFlag = x.TRIMFLAG,
            width = x.WIDTH,
            hExitAve = x.HEXITAVE,
            hExitMin = x.HEXITMIN,
            hExitMax = x.HEXITMAX,
            hExitSet = x.HEXITSET,
            hExitU = x.HEXITU,
            hExitL = x.HEXITL,
            hEntry = x.HENTRY,
            reduction = x.REDUCTION,
            vExit = x.VEXIT,
            coilLength = x.COILLENGTH,
            entyrWeight = x.ENTYR_WEIGHT,
            entryLength = x.ENTRY_LENGTH,
            entryWidth = x.ENTRY_WIDTH,
            crew = x.CREW,
            entryAlloyCode = x.ENTRY_ALLOYCODE,
            toc = x.TOC,
            tom = x.TOM,

            // HClassHead 指标组
            hClassHeadInd0 = x.HCLASSHEAD_IND0,
            hClassHeadInd1 = x.HCLASSHEAD_IND1,
            hClassHeadInd2 = x.HCLASSHEAD_IND2,
            hClassHeadInd3 = x.HCLASSHEAD_IND3,
            hClassHeadInd4 = x.HCLASSHEAD_IND4,
            hClassHeadInd5 = x.HCLASSHEAD_IND5,
            hClassHeadInd6 = x.HCLASSHEAD_IND6,
            hClassHeadInd7 = x.HCLASSHEAD_IND7,

            // HClassM 指标组
            hClassMInd0 = x.HCLASSM_IND0,
            hClassMInd1 = x.HCLASSM_IND1,
            hClassMInd2 = x.HCLASSM_IND2,
            hClassMInd3 = x.HCLASSM_IND3,
            hClassMInd4 = x.HCLASSM_IND4,
            hClassMInd5 = x.HCLASSM_IND5,
            hClassMInd6 = x.HCLASSM_IND6,
            hClassMInd7 = x.HCLASSM_IND7,

            // HClassTail 指标组
            hClassTailInd0 = x.HCLASSTAIL_IND0,
            hClassTailInd1 = x.HCLASSTAIL_IND1,
            hClassTailInd2 = x.HCLASSTAIL_IND2,
            hClassTailInd3 = x.HCLASSTAIL_IND3,
            hClassTailInd4 = x.HCLASSTAIL_IND4,
            hClassTailInd5 = x.HCLASSTAIL_IND5,
            hClassTailInd6 = x.HCLASSTAIL_IND6,
            hClassTailInd7 = x.HCLASSTAIL_IND7
        })
        .ToListAsync()
        };
    }

    public async Task<List<HmiProdhAllDto>> GetAllCoilsByTimeAsync(
    DateTime start, DateTime end)
    {
        var q = _ctx.HMI_V_PRODH_ALLs
            .AsNoTracking()
            .Where(x => x.PRODEND >= start && x.PRODEND < end);

        var items = await q
            .OrderBy(x => x.PRODEND)
            .Select(x => new HmiProdhAllDto
            {
                Meid = x.MEID,
                extId = x.EXTID,
                enExtId = x.ENEXTID,
                orExtId = x.OREXTID,
                alloyCode = x.ALLOYCODE,
                weight = x.WEIGHT,
                prodStart = x.PRODSTART,
                prodEnd = x.PRODEND,
                duration = x.DURATION,
                trimFlag = x.TRIMFLAG,
                width = x.WIDTH,
                hExitAve = x.HEXITAVE,
                hExitMin = x.HEXITMIN,
                hExitMax = x.HEXITMAX,
                hExitSet = x.HEXITSET,
                hExitU = x.HEXITU,
                hExitL = x.HEXITL,
                hEntry = x.HENTRY,
                reduction = x.REDUCTION,
                vExit = x.VEXIT,
                coilLength = x.COILLENGTH,
                entyrWeight = x.ENTYR_WEIGHT,
                entryLength = x.ENTRY_LENGTH,
                entryWidth = x.ENTRY_WIDTH,
                crew = x.CREW,
                entryAlloyCode = x.ENTRY_ALLOYCODE,
                toc = x.TOC,
                tom = x.TOM,

                // HClassHead
                hClassHeadInd0 = x.HCLASSHEAD_IND0,
                hClassHeadInd1 = x.HCLASSHEAD_IND1,
                hClassHeadInd2 = x.HCLASSHEAD_IND2,
                hClassHeadInd3 = x.HCLASSHEAD_IND3,
                hClassHeadInd4 = x.HCLASSHEAD_IND4,
                hClassHeadInd5 = x.HCLASSHEAD_IND5,
                hClassHeadInd6 = x.HCLASSHEAD_IND6,
                hClassHeadInd7 = x.HCLASSHEAD_IND7,

                // HClassM
                hClassMInd0 = x.HCLASSM_IND0,
                hClassMInd1 = x.HCLASSM_IND1,
                hClassMInd2 = x.HCLASSM_IND2,
                hClassMInd3 = x.HCLASSM_IND3,
                hClassMInd4 = x.HCLASSM_IND4,
                hClassMInd5 = x.HCLASSM_IND5,
                hClassMInd6 = x.HCLASSM_IND6,
                hClassMInd7 = x.HCLASSM_IND7,

                // HClassTail
                hClassTailInd0 = x.HCLASSTAIL_IND0,
                hClassTailInd1 = x.HCLASSTAIL_IND1,
                hClassTailInd2 = x.HCLASSTAIL_IND2,
                hClassTailInd3 = x.HCLASSTAIL_IND3,
                hClassTailInd4 = x.HCLASSTAIL_IND4,
                hClassTailInd5 = x.HCLASSTAIL_IND5,
                hClassTailInd6 = x.HCLASSTAIL_IND6,
                hClassTailInd7 = x.HCLASSTAIL_IND7
            })
            .ToListAsync();

        return items;
    }

    public async Task<PagedResultDto<HmiProdhAllDto>> GetCoilsByMonthPagedAsync(
        DateTime start, DateTime end, int pageIndex, int pageSize)
    {
        

        var q = _ctx.HMI_V_PRODH_ALLs
            .AsNoTracking()
            .Where(x => x.PRODEND >= start && x.PRODEND < end);

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.PRODEND)
            .Skip(pageIndex * pageSize)
            .Take(pageSize).Select(x=> new HmiProdhAllDto
            {
                Meid = x.MEID,
                extId = x.EXTID,
                enExtId = x.ENEXTID,
                orExtId = x.OREXTID,
                alloyCode = x.ALLOYCODE,
                weight = x.WEIGHT,
                prodStart = x.PRODSTART,
                prodEnd = x.PRODEND,
                duration = x.DURATION,
                trimFlag = x.TRIMFLAG,
                width = x.WIDTH,
                hExitAve = x.HEXITAVE,
                hExitMin = x.HEXITMIN,
                hExitMax = x.HEXITMAX,
                hExitSet = x.HEXITSET,
                hExitU = x.HEXITU,
                hExitL = x.HEXITL,
                hEntry = x.HENTRY,
                reduction = x.REDUCTION,
                vExit = x.VEXIT,
                coilLength = x.COILLENGTH,
                entyrWeight = x.ENTYR_WEIGHT,
                entryLength = x.ENTRY_LENGTH,
                entryWidth = x.ENTRY_WIDTH,
                crew = x.CREW,
                entryAlloyCode = x.ENTRY_ALLOYCODE,
                toc = x.TOC,
                tom = x.TOM,

                // HClassHead 指标组
                hClassHeadInd0 = x.HCLASSHEAD_IND0,
                hClassHeadInd1 = x.HCLASSHEAD_IND1,
                hClassHeadInd2 = x.HCLASSHEAD_IND2,
                hClassHeadInd3 = x.HCLASSHEAD_IND3,
                hClassHeadInd4 = x.HCLASSHEAD_IND4,
                hClassHeadInd5 = x.HCLASSHEAD_IND5,
                hClassHeadInd6 = x.HCLASSHEAD_IND6,
                hClassHeadInd7 = x.HCLASSHEAD_IND7,

                // HClassM 指标组
                hClassMInd0 = x.HCLASSM_IND0,
                hClassMInd1 = x.HCLASSM_IND1,
                hClassMInd2 = x.HCLASSM_IND2,
                hClassMInd3 = x.HCLASSM_IND3,
                hClassMInd4 = x.HCLASSM_IND4,
                hClassMInd5 = x.HCLASSM_IND5,
                hClassMInd6 = x.HCLASSM_IND6,
                hClassMInd7 = x.HCLASSM_IND7,

                // HClassTail 指标组
                hClassTailInd0 = x.HCLASSTAIL_IND0,
                hClassTailInd1 = x.HCLASSTAIL_IND1,
                hClassTailInd2 = x.HCLASSTAIL_IND2,
                hClassTailInd3 = x.HCLASSTAIL_IND3,
                hClassTailInd4 = x.HCLASSTAIL_IND4,
                hClassTailInd5 = x.HCLASSTAIL_IND5,
                hClassTailInd6 = x.HCLASSTAIL_IND6,
                hClassTailInd7 = x.HCLASSTAIL_IND7


            }
            )
            .ToListAsync();

        return new PagedResultDto<HmiProdhAllDto>(total, items);
    }

    public async Task<HmiProdhAllDto> GetOneCoilDetailAsync(string extId)
    {

        return await _ctx.HMI_V_PRODH_ALLs
            .AsNoTracking().Select(x => new HmiProdhAllDto()
            {
                Meid = x.MEID,
                extId = x.EXTID,
                enExtId = x.ENEXTID,
                orExtId = x.OREXTID,
                alloyCode = x.ALLOYCODE,
                weight = x.WEIGHT,
                prodStart = x.PRODSTART,
                prodEnd = x.PRODEND,
                duration = x.DURATION,
                trimFlag = x.TRIMFLAG,
                width = x.WIDTH,
                hExitAve = x.HEXITAVE,
                hExitMin = x.HEXITMIN,
                hExitMax = x.HEXITMAX,
                hExitSet = x.HEXITSET,
                hExitU = x.HEXITU,
                hExitL = x.HEXITL,
                hEntry = x.HENTRY,
                reduction = x.REDUCTION,
                vExit = x.VEXIT,
                coilLength = x.COILLENGTH,
                entyrWeight = x.ENTYR_WEIGHT,
                entryLength = x.ENTRY_LENGTH,
                entryWidth = x.ENTRY_WIDTH,
                crew = x.CREW,
                entryAlloyCode = x.ENTRY_ALLOYCODE,
                toc = x.TOC,
                tom = x.TOM,

                // HClassHead 指标组
                hClassHeadInd0 = x.HCLASSHEAD_IND0,
                hClassHeadInd1 = x.HCLASSHEAD_IND1,
                hClassHeadInd2 = x.HCLASSHEAD_IND2,
                hClassHeadInd3 = x.HCLASSHEAD_IND3,
                hClassHeadInd4 = x.HCLASSHEAD_IND4,
                hClassHeadInd5 = x.HCLASSHEAD_IND5,
                hClassHeadInd6 = x.HCLASSHEAD_IND6,
                hClassHeadInd7 = x.HCLASSHEAD_IND7,

                // HClassM 指标组
                hClassMInd0 = x.HCLASSM_IND0,
                hClassMInd1 = x.HCLASSM_IND1,
                hClassMInd2 = x.HCLASSM_IND2,
                hClassMInd3 = x.HCLASSM_IND3,
                hClassMInd4 = x.HCLASSM_IND4,
                hClassMInd5 = x.HCLASSM_IND5,
                hClassMInd6 = x.HCLASSM_IND6,
                hClassMInd7 = x.HCLASSM_IND7,

                // HClassTail 指标组
                hClassTailInd0 = x.HCLASSTAIL_IND0,
                hClassTailInd1 = x.HCLASSTAIL_IND1,
                hClassTailInd2 = x.HCLASSTAIL_IND2,
                hClassTailInd3 = x.HCLASSTAIL_IND3,
                hClassTailInd4 = x.HCLASSTAIL_IND4,
                hClassTailInd5 = x.HCLASSTAIL_IND5,
                hClassTailInd6 = x.HCLASSTAIL_IND6,
                hClassTailInd7 = x.HCLASSTAIL_IND7

            }).
         FirstOrDefaultAsync(x => x.extId == extId);

   


    }
}
