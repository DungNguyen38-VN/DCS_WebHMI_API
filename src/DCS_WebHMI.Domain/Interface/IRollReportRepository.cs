using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using DCS_WebHMI.Application.Contracts.Shared.Dtos;

namespace DCS_WebHMI.Domain.RollReport
{
    public interface IRollReportRepository
    {
        Task<PagedRollHistoryResult> GetRollHistoryPagedAsync(
            DateTime startTime,
            DateTime endTime,
            string rollId = null,
            int? standId = null,
            string rollPos = null,
            string rollType = null,
            int pageIndex = 0,
            int pageSize = 30,
            CancellationToken cancellationToken = default
        );

        Task<List<string>> GetAllRollIdsAsync(string keyword, int take = 50);

        Task<List<RollDataHistoryDtos>> GetHistoryForAllAsync(
             DateTime startTime,
             DateTime endTime,
             string rollId = null,
             int? standId = null,
             string rollPos = null,
             string rollType = null,
             //int pageIndex = 0,
             //int pageSize = 30,
             CancellationToken cancellationToken = default);
    }
}