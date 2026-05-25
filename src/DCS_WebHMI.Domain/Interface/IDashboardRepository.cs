using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using DCS_WebHMI.Domain.Result;
using DCS_WebHMI.Domain.Entities;
namespace DCS_WebHMI.Domain.Dashboard
{
    public interface IDashboardRepository 
    {
        Task<List<DailyProductionResult>> GetDailyProductionAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default
        );

        Task<List<CrewStatResult>> GetCrewStatsAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default
        );

        Task<List<SteelGradePieResult>> GetSteelGradePieAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default
        );

        Task<List<AreaDowntimeResult>> GetAreaDowntimeAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default
        );

        Task<List<DailyDefectResult>> GetDailyDefectsAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default
        );

        Task<List<DailyQualityRateResult>> GetDailyQualityRateAsync(
            DateTime start,
            DateTime end,
            CancellationToken cancellationToken = default
        );

        Task<CoilDetailResult> GetCoilDetailAsync(string exitId);
    }
}