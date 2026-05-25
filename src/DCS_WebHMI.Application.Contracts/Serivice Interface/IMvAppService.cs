using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.MV
{
    public interface IMVAppService : IApplicationService
    {
        Task<List<CoilOptionDto>> GetCoilOptionsAsync(string keyword, int take);

        Task<CoilBasicInfoDto> GetCoilBasicInfoAsync(string exCoilId);

        Task<List<MeasurementOptionDto>> GetMeasurementOptionsAsync(bool onlyActive);

        Task<List<CurveSeriesDto>> GetMeasurementSeriesAsync(string exCoilId, string[] reqNames);

        Task<List<CurveSeriesDto>> GetMeasurementSeriesSegmentAsync(string exCoilId, string[] reqNames, int skip, int take);

        Task<List<CurveSeriesDto>> GetMeasurementSeriesRangeAsync(string exCoilId, string[] reqNames, int startRecId, int endRecId);

        Task<List<CurveSeriesDto>> GetMeasurementSeriesDistanceRangeAsync(long meId, string[] reqNames, int baseIndex, decimal startDistance, decimal endDistance, bool posSelect);

        Task<long> GetCoilMeIdAsync(string exCoilId);
    }
}