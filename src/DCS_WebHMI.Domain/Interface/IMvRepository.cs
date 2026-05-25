
using System.Collections.Generic;
using System.Threading.Tasks;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;

namespace DCS_WebHMI.Domain.MV
{
    public interface IMVRepository
    {
        Task<List<CoilOptionDto>> GetCoilOptionsAsync(string keyword, int take);

        Task<CoilBasicInfoDto> GetCoilBasicInfoAsync(string exCoilId);

        Task<List<MeasurementOptionDto>> GetMeasurementOptionsAsync(bool onlyActive);

        Task<List<CurveSeriesDto>> GetMeasurementSeriesAsync(string exCoilId, IEnumerable<string> reqNames);

        Task<List<CurveSeriesDto>> GetMeasurementSeriesSegmentAsync(string exCoilId, IEnumerable<string> reqNames, int skip, int take);

        Task<List<CurveSeriesDto>> GetMeasurementSeriesRangeAsync(string exCoilId, IEnumerable<string> reqNames, int startRecId, int endRecId);

        Task<List<CurveSeriesDto>> GetMeasurementSeriesDistanceRangeAsync(long meId, string[] reqNames, int baseIndex, decimal startDistance, decimal endDistance, bool posSelect);

        Task<long> GetCoilMeIdAsync(string exCoilId);
    }
}
