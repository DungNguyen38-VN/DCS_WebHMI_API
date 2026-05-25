using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.MonthProductions
{

public interface IMonthReportAppService : IApplicationService
{
        Task<ApiResult<MonthProductionSummary>> GetSummary(DateTime start, DateTime end);

        Task<ApiResult<PagedResultDto<HmiProdhAllDto>>> GetPaged(
                DateTime start, DateTime end, int page, int size);
        Task<ApiResult<List<HmiProdhAllDto>>> GetAll(
           DateTime start, DateTime end);
    //Task<HmiProdhAllDto> GetCoilDetailAsync(string extId);

    Task<byte[]> ExportPdfAsync(DateTime start, DateTime end);

    Task<byte[]> ExportExcelAsync(DateTime start, DateTime end);
}
}