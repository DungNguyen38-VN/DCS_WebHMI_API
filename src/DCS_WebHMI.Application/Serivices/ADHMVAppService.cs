using AutoMapper;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Application.Contracts.Shared.Mapping;
using DCS_WebHMI.Cache.ADH;
using DCS_WebHMI.Dashboard;
using Microsoft.AspNetCore.Mvc;     // 必须
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.AspNetCore.Mvc;      // 必  
//using Microsoft.AspNetCore.Mvc;

namespace DCS_WebHMI.ADHMVAppService
{
         
    public class ADHMVAppService : ApplicationService,IADHMVAppService
    {
        private readonly IADHMVRepository _adhMvRepository;
        private readonly ILogger<ADHMVAppService> _logger;
        private readonly IMapper _mapper;
        public ADHMVAppService(IADHMVRepository adhMvRepository,
            IMapper mapper,
            ILogger<ADHMVAppService> logger)

        {
            _adhMvRepository = adhMvRepository;
            _mapper = mapper;
            _logger = logger;
        }



        // 获取位置（自动缓存）
        public async Task<List<PositionOptionDto>> PostPositions()
        {
            return await _adhMvRepository.GetAllPositionsAsync();
        }

        // 获取测量值（自动缓存）
        public async Task<ApiResult<List<MeasurementOptionDto>>> PostMeasurementValues(string positionName)
        {
            try
            {
                var result = await _adhMvRepository.GetMeasurementValuesByPositionAsync(positionName);
                if (result == null)
                {
                    _logger.LogWarning("未查询测量值数据");
                    return new ApiResult<List<MeasurementOptionDto>>
                    {
                        Status = "Not Found",
                        Message = "未查询到测量值数据",
                        Code = 404,
                        Data = null
                    };

                }
                else
                    _logger.LogInformation("查询测量值成功");


                return new ApiResult<List<MeasurementOptionDto>>
                {
                    Data = result
                };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "测量值名称查询异常");
                return new ApiResult<List<MeasurementOptionDto>>
                {
                    Status = "error",
                    Message = ex.Message,
                    Code = 500,
                    Data = null
                };
            }

        }

        // 获取测量数据（自动缓存，5分钟过期）
        public async Task<ApiResult<List<ADHCurveSeriesDto>>> PostCoilMeasurementData(CoilMeasurementDataRequest requestData)
        {
            _logger.LogInformation(" begin PostCoilMeasurementData");
            try
            {
                var result = await _adhMvRepository.GetMeasurementDataByCoilAsync(requestData.exCoilId, requestData.measurementNames);

                if (result == null)
                {
                    _logger.LogWarning("未查询到钢卷 exCoilId={ExCoilId} 的测量值数据", requestData.exCoilId);
                    return new ApiResult<List<ADHCurveSeriesDto>>
                    {
                        Status = "Not Found",
                        Message = "未查询到钢卷,exCoilId=" + requestData.exCoilId + "测量值数据",
                        Code = 404,
                        Data = null
                    };

                }
                else
                    _logger.LogInformation("查询钢卷测量值成功，exCoilId={ExCoilId}", requestData.exCoilId);


                return new ApiResult<List<ADHCurveSeriesDto>>
                {
                    Data = result
                };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查询钢卷测量值异常，exCoilId={ExCoilId}", requestData.exCoilId);
                return new ApiResult<List<ADHCurveSeriesDto>>
                {
                    Status = "error",
                    Message = ex.Message,
                    Code = 500,
                    Data = null
                };
            }
        }

        public async Task<ApiResult<List<ADHCurveSeriesDto>>>PostMeasurementSeriesDistanceRange(MeasurementSeriesDistanceRangeRequest request)
        {
            try
            {
                _logger.LogInformation(" PostMeasurementSeriesDistanceRange");

                var result = await _adhMvRepository.GetMeasurementDataByCoilAsync(request.meid, request.keys, (float)request.startDist, (float)request.endDistance, 2000);

                if (result == null)
                {
                    _logger.LogWarning("未查询到钢卷 exCoilId={ExCoilId} 的测量值数据", request.meid);
                    return new ApiResult<List<ADHCurveSeriesDto>>
                    {
                        Status = "Not Found",
                        Message = "未查询到钢卷,meid=" + request.meid + "测量值数据",
                        Code = 404,
                        Data = null
                    };

                }
                else
                    _logger.LogInformation("查询钢卷测量值成功，meId={meid}", request.meid);


                return new ApiResult<List<ADHCurveSeriesDto>>
                {
                    Data = result
                };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查询钢卷基础信息异常，meId={meid}", request.meid);
                return new ApiResult<List<ADHCurveSeriesDto>>
                {
                    Status = "error",
                    Message = ex.Message,
                    Code = 500,
                    Data = null
                };
            }

        }

        public async Task<ApiResult<List<CoilOptionDto>>> PostCoilOptionsAsync(CoilOptionsRequestBody CoilOptions)
        {
            try
            {
                _logger.LogInformation("开始获取钢卷下拉选项，关键词={Keyword}, 条数={Take}", CoilOptions.keyword, CoilOptions.take);
                var result = await _adhMvRepository.GetCoilOptionsAsync(CoilOptions.keyword, CoilOptions.take);
                _logger.LogInformation("获取钢卷选项完成，共 {Count} 条", result.Count);
                //return result;
                return new ApiResult<List<CoilOptionDto>>
                {
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取钢卷选项异常");
                return new ApiResult<List<CoilOptionDto>>
                {
                    Status = "error",
                    Message = ex.Message,
                    Code = 500,
                    Data = null
                };
            }
        }

        public async Task<ApiResult<CoilBasicInfoDto>> PostCoilBasicInfoAsync(string exCoilId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(exCoilId))
                {
                    _logger.LogWarning("查询钢卷基础信息：exCoilId 为空");
                    return null;
                }

                _logger.LogInformation("开始查询钢卷基础信息，exCoilId={ExCoilId}", exCoilId);
                var result = await _adhMvRepository.GetCoilBasicInfoAsync(exCoilId);

                if (result == null)
                {
                    _logger.LogWarning("未查询到钢卷基础信息，exCoilId={ExCoilId}", exCoilId);
                    return new ApiResult<CoilBasicInfoDto>
                    {
                        Status = "Not Found",
                        Message = "未查询到钢卷基础信息,exCoilId=" + exCoilId,
                        Code = 404,
                        Data = null
                    };

                }
                else
                    _logger.LogInformation("查询钢卷基础信息成功，exCoilId={ExCoilId}", exCoilId);

                //return result;
                return new ApiResult<CoilBasicInfoDto>
                {
                    Data = result
                }; 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查询钢卷基础信息异常，exCoilId={ExCoilId}", exCoilId);
                return new ApiResult<CoilBasicInfoDto>
                {
                    Status = "error",
                    Message = ex.Message,
                    Code = 500,
                    Data = null
                };
            }
        }
    }
}
