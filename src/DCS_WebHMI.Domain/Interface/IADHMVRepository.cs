// DCS_WebHMI.Domain/ADH/IADHMVRepository.cs
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Application.Contracts.Shared.Mapping;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DCS_WebHMI.Cache.ADH
{
    public interface IADHMVRepository
    {
        // 位置和测量值列表
        Task<List<PositionOptionDto>> GetAllPositionsAsync();
        Task<List<MeasurementOptionDto>> GetMeasurementValuesByPositionAsync(string positionName);

        // 智能查询
        Task<List<ADHCurveSeriesDto>> GetMeasurementDataIntelligentAsync(
            string exCoilId,
            List<string> measurementNames,
            float startLength,
            float endLength,
            int targetPoints = 2000);

        // 钢卷摘要
        Task<CoilSummaryDto> GetCoilSummaryAsync(string exCoilId);

        // 预加载
        Task PreloadCommonMeasurementsAsync(string exCoilId, List<string> commonMeasurements);

        // 主动加载缓存
        Task<ADHCurveSeriesDto> LoadAndProcessDataForCacheAsync(
            string exCoilId,
            string measurementName,
            float startLength,
            float endLength,
            int targetPoints);

        // ⭐ 根据钢卷号和测量值名称列表获取所有测量数据
        Task<List<ADHCurveSeriesDto>> GetMeasurementDataByCoilAsync(
            string exCoilId,
            List<string> measurementNames);

        // ⭐ 带长度范围的重载
        Task<List<ADHCurveSeriesDto>> GetMeasurementDataByCoilAsync(
           // string exCoilId,
           long meid,
            List<string> measurementNames,
            float startLength,
            float endLength,
            int targetPoints = 2000);

        Task<List<CoilOptionDto>> GetCoilOptionsAsync(string keyword = "", int take = 50);
        Task<CoilBasicInfoDto> GetCoilBasicInfoAsync(string exCoilId);
    }
}