using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.Application.RollReport
{
    public interface IRollReportAppService : IApplicationService
    {
        Task<ApiResult<PagedRollHistoryDto<RollDataHistoryDtos>>> PostRollHistoryPagedAsync(
            DateTime startTime,
            DateTime endTime,
            string rollId = null,
            int? standId = null,
            string rollPos = null,
            string rollType = null,
            int pageIndex = 0,
            int pageSize = 30);

        Task<ApiResult<List<string>>> PostAllRollIdsAsync(RollOptionsRequestBody rollOptions );

        Task<ApiResult<List<RollDataHistoryDtos>>> PostRollHistoryAllAsync(
            DateTime startTime,
            DateTime endTime,
            string rollId = null,
            int? standId = null,
            string rollPos = null,
            string rollType = null);
    }
}