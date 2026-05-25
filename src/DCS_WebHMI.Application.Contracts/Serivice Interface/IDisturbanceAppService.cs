using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.Application.Contracts.Shared
{
    public interface IDisturbanceAppService : IApplicationService
    {
        Task<ApiResult<PagedResult<DisturbanceDtos>>> GetDisturbancePagedAsync(
            DisturbancePagedRequestDto disturbancePaged);

        Task<ApiResult<List<DisturbanceDtos>>> GetDisturbanceAsync(
           DisturbanceRequestDto disturbance);
    }
}