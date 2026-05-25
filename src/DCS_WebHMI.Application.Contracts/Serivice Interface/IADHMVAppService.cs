using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Application.Contracts.Shared.Mapping;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.ADHMVAppService
{
    public interface IADHMVAppService : IApplicationService
    {
        Task<List<PositionOptionDto>> PostPositions();
        Task<ApiResult<List<MeasurementOptionDto>>> PostMeasurementValues(string positionName);
        Task<ApiResult<List<ADHCurveSeriesDto>>> PostCoilMeasurementData(CoilMeasurementDataRequest requestData);
        Task<ApiResult<List<ADHCurveSeriesDto>>> PostMeasurementSeriesDistanceRange(MeasurementSeriesDistanceRangeRequest request);
        Task<ApiResult<List<CoilOptionDto>>> PostCoilOptionsAsync(CoilOptionsRequestBody CoilOptions);
        Task<ApiResult<CoilBasicInfoDto>> PostCoilBasicInfoAsync(string exCoilId);
    }
}
