
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DCS_WebHMI.Domain.Defect
{
    public interface IDefectRepository
    {
        Task<PagedResult<DefectDto>> GetDefectsAsync(DefectQuery input);
        Task<IList<DefectDto>> GetDefectsByCoilAsync(string coil, DateTime? start, DateTime? end);
        Task<IList<string>> GetRecentCoilOptionsAsync(string keyword, int take);
    }
}