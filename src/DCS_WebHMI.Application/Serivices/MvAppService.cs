using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Domain.MV;
using Microsoft.Extensions.Logging;
using System;

namespace DCS_WebHMI.MV
{
    public class MvAppService : ApplicationService, IMVAppService
    {
        private readonly IMVRepository _mvRepository;
        private readonly ILogger<MvAppService> _logger;

        public MvAppService(IMVRepository mvRepository, ILogger<MvAppService> logger)
        {
            _mvRepository = mvRepository;
            _logger = logger;
        }

        public async Task<List<CoilOptionDto>> GetCoilOptionsAsync(string keyword="", int take=50)
        {
            try
            {
                _logger.LogInformation("开始获取钢卷下拉选项，关键词={Keyword}, 条数={Take}", keyword, take);
                var result = await _mvRepository.GetCoilOptionsAsync(keyword, take);
                _logger.LogInformation("获取钢卷选项完成，共 {Count} 条", result.Count);
               return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取钢卷选项异常");
                throw;
            }
        }

        public async Task<CoilBasicInfoDto> GetCoilBasicInfoAsync(string exCoilId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(exCoilId))
                {
                    _logger.LogWarning("查询钢卷基础信息：exCoilId 为空");
                    return null;
                }

                _logger.LogInformation("开始查询钢卷基础信息，exCoilId={ExCoilId}", exCoilId);
                var result = await _mvRepository.GetCoilBasicInfoAsync(exCoilId);

                if (result == null)
                    _logger.LogWarning("未查询到钢卷基础信息，exCoilId={ExCoilId}", exCoilId);
                else
                    _logger.LogInformation("查询钢卷基础信息成功，exCoilId={ExCoilId}", exCoilId);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查询钢卷基础信息异常，exCoilId={ExCoilId}", exCoilId);
                throw;
            }
        }

        public async Task<List<MeasurementOptionDto>> GetMeasurementOptionsAsync(bool onlyActive)
        {
            try
            {
                _logger.LogInformation("开始获取测量项选项，仅启用={OnlyActive}", onlyActive);
                var result = await _mvRepository.GetMeasurementOptionsAsync(onlyActive);
                _logger.LogInformation("获取测量项选项完成，共 {Count} 条", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取测量项选项异常");
                throw;
            }
        }

        public async Task<List<CurveSeriesDto>> GetMeasurementSeriesAsync(string exCoilId, string[] reqNames)
        {
            try
            {
                _logger.LogInformation("开始获取测量曲线数据，exCoilId={ExCoilId}，测量项={ReqNames}", exCoilId, string.Join(",", reqNames ?? Array.Empty<string>()));
                var result = await _mvRepository.GetMeasurementSeriesAsync(exCoilId, reqNames);
                _logger.LogInformation("获取测量曲线数据完成，返回 {Count} 组曲线", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取测量曲线数据异常，exCoilId={ExCoilId}", exCoilId);
                throw;
            }
        }

        public async Task<List<CurveSeriesDto>> GetMeasurementSeriesSegmentAsync(string exCoilId, string[] reqNames, int skip, int take)
        {
            try
            {
                _logger.LogInformation("开始分段获取测量曲线，exCoilId={ExCoilId}，skip={Skip}，take={Take}", exCoilId, skip, take);
                var result = await _mvRepository.GetMeasurementSeriesSegmentAsync(exCoilId, reqNames, skip, take);
                _logger.LogInformation("分段获取曲线完成，返回 {Count} 组", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "分段获取测量曲线异常");
                throw;
            }
        }

        public async Task<List<CurveSeriesDto>> GetMeasurementSeriesRangeAsync(string exCoilId, string[] reqNames, int startRecId, int endRecId)
        {
            try
            {
                _logger.LogInformation("开始按记录范围获取曲线，exCoilId={ExCoilId}，startRecId={StartRecId}，endRecId={EndRecId}", exCoilId, startRecId, endRecId);
                var result = await _mvRepository.GetMeasurementSeriesRangeAsync(exCoilId, reqNames, startRecId, endRecId);
                _logger.LogInformation("按范围获取曲线完成，返回 {Count} 组", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "按记录范围获取曲线异常");
                throw;
            }
        }

        public async Task<List<CurveSeriesDto>> GetMeasurementSeriesDistanceRangeAsync(long meId, string[] reqNames, int baseIndex, decimal startDistance, decimal endDistance, bool posSelect)
        {
            try
            {
                _logger.LogInformation("开始按距离范围获取曲线，meId={MeId}，baseIndex={BaseIndex}，start={StartDistance}，end={EndDistance}", meId, baseIndex, startDistance, endDistance);
                var result = await _mvRepository.GetMeasurementSeriesDistanceRangeAsync(meId, reqNames, baseIndex, startDistance, endDistance, posSelect);
                _logger.LogInformation("按距离范围获取曲线完成，返回 {Count} 组", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "按距离范围获取曲线异常，meId={MeId}", meId);
                throw;
            }
        }

        public async Task<long> GetCoilMeIdAsync(string exCoilId)
        {
            try
            {
                _logger.LogInformation("开始获取钢卷对应的 MeId，exCoilId={ExCoilId}", exCoilId);
                var meId = await _mvRepository.GetCoilMeIdAsync(exCoilId);
                _logger.LogInformation("获取 MeId 完成：{MeId}，exCoilId={ExCoilId}", meId, exCoilId);
                return meId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取钢卷 MeId 异常，exCoilId={ExCoilId}", exCoilId);
                throw;
            }
        }
    }
}