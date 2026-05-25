using DCS_WebHMI.Application.Contracts.Shared.Dtos;


using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.Dashboard
{
    public interface IDashboardAppService : IApplicationService
    {
        Task<List<DailyProductionDto>> GetDailyProductionAsync(DateTime start, DateTime end);

        Task<List<CrewStatDto>> GetCrewStatsAsync(DateTime start, DateTime end);

        Task<List<SteelGradePieDto>> GetSteelGradePieAsync(DateTime start, DateTime end);

        Task<List<AreaDowntimeDto>> GetAreaDowntimeAsync(DateTime start, DateTime end);

        Task<List<DailyDefectDto>> GetDailyDefectsAsync(DateTime start, DateTime end);

        Task<List<DailyQualityRateDto>> GetDailyQualityRateAsync(DateTime start, DateTime end);

        Task<CoilDetailDto> GetCoilDetailAsync(string exitId);
        //Task<DashboardSummary> PostSummary(DashboardRequestDtos dashboardRequestDtos);
        Task<ApiResult<DashboardSummary>> PostSummaryAsync(DashboardRequestDtos input);
    }
}