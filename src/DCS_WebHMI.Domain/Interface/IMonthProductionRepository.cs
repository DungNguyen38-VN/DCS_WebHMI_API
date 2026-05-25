using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
namespace DCS_WebHMI.Domain.MonthProduction
{

public interface IMonthProductionRepository 
{
    Task<MonthProductionSummary> GetMonthlySummaryAsync(DateTime start, DateTime end);

    Task<PagedResultDto<HmiProdhAllDto>> GetCoilsByMonthPagedAsync(
        DateTime start, DateTime end, int pageIndex, int pageSize);
    Task<List<HmiProdhAllDto>> GetAllCoilsByTimeAsync(
        DateTime start, DateTime end);
    Task<HmiProdhAllDto> GetOneCoilDetailAsync(string extId);
}
}