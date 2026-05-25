using AutoMapper;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Domain.DisturbanceRepository;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using DCS_WebHMI.Application.Contracts.Shared;

namespace DCS_WebHMI.Application.DisturbanceAppService
{
    public class DisturbanceAppService : ApplicationService, IDisturbanceAppService
    {
        private readonly IDisturbanceRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<DisturbanceAppService> _logger;

        public DisturbanceAppService(
            IDisturbanceRepository repository,
            IMapper mapper,
            ILogger<DisturbanceAppService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        // -------------------------------------------------------
        // 分页查询停机记录
        // -------------------------------------------------------
        public async Task<ApiResult<PagedResult<DisturbanceDtos>>> GetDisturbancePagedAsync(
          DisturbancePagedRequestDto disturbancePaged)
        {
            try
            {
                _logger.LogInformation(
                    "开始分页查询停机记录：时间={StartTime:yyyy-MM-dd HH:mm}~{EndTime:yyyy-MM-dd HH:mm}，AreaId={AreaId}，Crew={Crew}，Reason={Reason}，页码={PageIndex}，每页={PageSize}",
                    disturbancePaged.startTime, disturbancePaged.endTime, disturbancePaged.areaId, disturbancePaged.crew, disturbancePaged.reason, disturbancePaged.pageIndex, disturbancePaged.pageSize);

                var result = await _repository.GetDisturbancePagedAsync(
                     disturbancePaged.startTime,
                     disturbancePaged.endTime,
                     disturbancePaged.areaId,
                     disturbancePaged.crew,
                     disturbancePaged.reason,
                     disturbancePaged.pageIndex,
                    disturbancePaged.pageSize
                );

                var items = _mapper.Map<List<DisturbanceDtos>>(result.items);

                _logger.LogInformation("停机记录分页查询完成，总条数：{TotalCount}", result.totalCount);

                var list = new PagedResult<DisturbanceDtos>
                {
                    totalCount = result.totalCount,
                    pageIndex = result.pageIndex,
                    pageSize = result.pageSize,
                    items = items
                };

                return new ApiResult<PagedResult<DisturbanceDtos>>
                {
                    Data = list
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "分页查询停机记录异常");
               

                // ✅ 异常也返回统一格式
                return new ApiResult<PagedResult<DisturbanceDtos>>
                {
                    Status = "error",
                    Message = ex.Message,
                    Code = 500,
                    Data = null
                };
            }
        }

        // -------------------------------------------------------
        // 获取停机记录（不分页，用于导出）
        // -------------------------------------------------------
        public async Task<ApiResult<List<DisturbanceDtos>>> GetDisturbanceAsync(
            DisturbanceRequestDto disturbance)
        {
            try
            {
                _logger.LogInformation(
                    "开始查询停机导出记录：时间={StartTime:yyyy-MM-dd HH:mm}~{EndTime:yyyy-MM-dd HH:mm}，AreaId={AreaId}，ShiftNo={ShiftNo}，Reason={Reason}",
                    disturbance.startTime, disturbance.endTime, disturbance.areaId, disturbance.shiftNo, disturbance.reason);

                var list = await _repository.GetDisturbanceAsync(
                    disturbance.startTime,
                    disturbance.endTime,
                    disturbance.areaId,
                    disturbance.shiftNo,
                    disturbance.reason
                );

                var dtoList = _mapper.Map<List<DisturbanceDtos>>(list);

                _logger.LogInformation("停机导出记录查询完成，共 {Count} 条", dtoList.Count);
                //return dtoList;
                return new ApiResult<List<DisturbanceDtos>>
                {
                    Data = dtoList
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取 DashboardSummary 异常");

                // ✅ 异常也返回统一格式
                return new ApiResult<List<DisturbanceDtos>>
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