using AutoMapper;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Domain.RollReport;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.Application.RollReport
{
    public class RollReportAppService : ApplicationService, IRollReportAppService
    {
        private readonly IRollReportRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<RollReportAppService> _logger;

        public RollReportAppService(
            IRollReportRepository repository,
            IMapper mapper,
            ILogger<RollReportAppService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        // -------------------------------------------------------
        // 分页查询 Roll 历史记录
        // -------------------------------------------------------
        public async Task<ApiResult<PagedRollHistoryDto<RollDataHistoryDtos>>> PostRollHistoryPagedAsync(
            DateTime startTime,
            DateTime endTime,
            string rollId = null,
            int? standId = null,
            string rollPos = null,
            string rollType = null,
            int pageIndex = 0,
            int pageSize = 30)
        {
            try
            {
                _logger.LogInformation(
                    "开始分页查询轧辊历史记录：时间={StartTime:yyyy-MM-dd HH:mm}~{EndTime:yyyy-MM-dd HH:mm}，RollId={RollId}，StandId={StandId}，RollPos={RollPos}，RollType={RollType}，页码={PageIndex}，每页={PageSize}",
                    startTime, endTime, rollId, standId, rollPos, rollType, pageIndex, pageSize);

                var result = await _repository.GetRollHistoryPagedAsync(
                    startTime,
                    endTime,
                    rollId,
                    standId,
                    rollPos,
                    rollType,
                    pageIndex,
                    pageSize
                );

               

                _logger.LogInformation("轧辊历史分页查询完成，总条数：{TotalCount}", result.TotalCount);

                var data = new PagedRollHistoryDto<RollDataHistoryDtos>
                {
                    totalCount = result.TotalCount,
                    pageIndex = result.PageIndex,
                    pageSize = result.PageSize,
                    items = result.Items
                };
                return new ApiResult<PagedRollHistoryDto<RollDataHistoryDtos>>
                {
                    Data = data
                };



            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "分页查询轧辊历史记录异常");
                throw;
            }
        }

        // -------------------------------------------------------
        // 获取所有 Roll ID（用于下拉或自动补全）
        // -------------------------------------------------------
        public async Task<ApiResult<List<string>>> PostAllRollIdsAsync(RollOptionsRequestBody rollOptions)
        {
            try
            {
                string keyword = rollOptions.keyword;
                int take = rollOptions.take;
                _logger.LogInformation("开始获取轧辊ID下拉选项，关键词={Keyword}，数量={Take}", keyword, take);

                var result = await _repository.GetAllRollIdsAsync(keyword, take);

                _logger.LogInformation("获取轧辊ID完成，共 {Count} 条", result.Count);

                return new ApiResult<List<string>>
                {
                    Data = result
                };

                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取轧辊ID下拉选项异常");
                

                // ✅ 异常也返回统一格式
                return new ApiResult<List<string>>
                {
                    Status = "error",
                    Message = ex.Message,
                    Code = 500,
                    Data = null
                };
            }
        }

        // -------------------------------------------------------
        // 获取整月历史记录（不分页，用于导出）
        // -------------------------------------------------------
        public async Task<ApiResult<List<RollDataHistoryDtos>>> PostRollHistoryAllAsync(
            DateTime startTime,
            DateTime endTime,
            string rollId = null,
            int? standId = null,
            string rollPos = null,
            string rollType = null)
        {
            try
            {
                //_logger.LogInformation("开始获取轧辊历史记录，月份={Month:yyyy-MM}", month);

                var list = await _repository.GetHistoryForAllAsync(startTime, endTime, rollId, standId, rollPos, rollType);
               // var dtoList = _mapper.Map<List<RollHistoryDto>>(list);

                _logger.LogInformation("整月轧辊历史记录查询完成，共 {Count} 条", list.Count);
               
                return new ApiResult<List<RollDataHistoryDtos>>
                {
                    Data = list
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取整月轧辊历史记录异常");
                return new ApiResult<List<RollDataHistoryDtos>>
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