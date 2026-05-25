
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.Defect
{
    public interface IDefectAppService : IApplicationService
    {
        Task<PagedResult<DefectDto>> GetDefectsAsync(DefectQuery query);
        Task<IList<DefectDto>> GetByCoilAsync(string coil, DateTime? start, DateTime? end);
        Task<IList<string>> GetRecentCoilOptionsAsync(string keyword, int take);
    }
}