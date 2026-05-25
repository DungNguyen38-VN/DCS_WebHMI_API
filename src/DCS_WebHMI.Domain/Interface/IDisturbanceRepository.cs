using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using DCS_WebHMI.Application.Contracts.Shared.Dtos;

namespace DCS_WebHMI.Domain.DisturbanceRepository
{
    public interface IDisturbanceRepository 
    {
        Task<PagedResult<DisturbanceDtos>> GetDisturbancePagedAsync(
            DateTime startTime,
            DateTime endTime,
            string areaId = null,
            string Crew = null,
            string reason = null,
            int pageIndex = 0,
            int pageSize = 30);

        Task<List<DisturbanceDtos>> GetDisturbanceAsync(
            DateTime startTime,
            DateTime endTime,
            int? areaId = null,
            short? shiftNo = null,
            string reason = null);
    }

}
