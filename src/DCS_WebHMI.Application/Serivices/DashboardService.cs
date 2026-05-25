using AutoMapper;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Application.Contracts.Shared.Function;
using DCS_WebHMI.Domain.Dashboard;
using DCS_WebHMI.Domain.Entities;
using Microsoft.Extensions.Logging;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.Dashboard
{
    public class DashboardAppService : ApplicationService, IDashboardAppService
    {
        private readonly IDashboardRepository _dashboardRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<DashboardAppService> _logger;

        public DashboardAppService(
            IDashboardRepository dashboardRepository,
            IMapper mapper,
            ILogger<DashboardAppService> logger) // 注入日志
        {
            _dashboardRepository = dashboardRepository;
            _mapper = mapper;
            _logger = logger;
        }

        // ------------------------------------------------------
        // Daily Production
        // ------------------------------------------------------
        public async Task<List<DailyProductionDto>> GetDailyProductionAsync(DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("开始获取日产量统计：开始时间={Start}, 结束时间={End}", start, end);

                var results = await _dashboardRepository.GetDailyProductionAsync(start, end);

                _logger.LogInformation("日产量统计查询完成，共返回 {Count} 条数据", results.Count);

                var dtoList = _mapper.Map<List<DailyProductionDto>>(results);

                _logger.LogInformation("日产量统计映射 DTO 完成");
                return dtoList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取日产量统计异常");
                throw; // 继续抛出，不影响流程
            }
        }

        // ------------------------------------------------------
        // Crew Statistics
        // ------------------------------------------------------
        public async Task<List<CrewStatDto>> GetCrewStatsAsync(DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("开始获取班组统计：开始时间={Start}, 结束时间={End}", start, end);

                var results = await _dashboardRepository.GetCrewStatsAsync(start, end);

                _logger.LogInformation("班组统计查询完成，共返回 {Count} 条数据", results.Count);

                var dtoList = _mapper.Map<List<CrewStatDto>>(results);
                return dtoList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取班组统计异常");
                throw;
            }
        }

        // ------------------------------------------------------
        // Steel Grade Pie
        // ------------------------------------------------------
        public async Task<List<SteelGradePieDto>> GetSteelGradePieAsync(DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("开始获取钢种饼图：开始时间={Start}, 结束时间={End}", start, end);

                var results = await _dashboardRepository.GetSteelGradePieAsync(start, end);

                _logger.LogInformation("钢种饼图查询完成，共返回 {Count} 条数据", results.Count);
                return _mapper.Map<List<SteelGradePieDto>>(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取钢种饼图异常");
                throw;
            }
        }

        // ------------------------------------------------------
        // Area Downtime
        // ------------------------------------------------------
        public async Task<List<AreaDowntimeDto>> GetAreaDowntimeAsync(DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("开始获取区域停机统计：开始时间={Start}, 结束时间={End}", start, end);

                var results = await _dashboardRepository.GetAreaDowntimeAsync(start, end);

                _logger.LogInformation("区域停机统计查询完成，共返回 {Count} 条数据", results.Count);
                return _mapper.Map<List<AreaDowntimeDto>>(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取区域停机统计异常");
                throw;
            }
        }

        // ------------------------------------------------------
        // Daily Defects
        // ------------------------------------------------------
        public async Task<List<DailyDefectDto>> GetDailyDefectsAsync(DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("开始获取日缺陷统计：开始时间={Start}, 结束时间={End}", start, end);

                var results = await _dashboardRepository.GetDailyDefectsAsync(start, end);

                _logger.LogInformation("日缺陷统计查询完成，共返回 {Count} 条数据", results.Count);
                return _mapper.Map<List<DailyDefectDto>>(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取日缺陷统计异常");
                throw;
            }
        }

        // ------------------------------------------------------
        // Daily Quality Rate
        // ------------------------------------------------------
        public async Task<List<DailyQualityRateDto>> GetDailyQualityRateAsync(DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("开始获取日合格率统计：开始时间={Start}, 结束时间={End}", start, end);

                var results = await _dashboardRepository.GetDailyQualityRateAsync(start, end);

                _logger.LogInformation("日合格率统计查询完成，共返回 {Count} 条数据", results.Count);
                return _mapper.Map<List<DailyQualityRateDto>>(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取日合格率统计异常");
                throw;
            }
        }

        // ------------------------------------------------------
        // Coil Detail
        // ------------------------------------------------------
        public async Task<CoilDetailDto> GetCoilDetailAsync(string exitId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(exitId))
                {
                    _logger.LogWarning("获取钢卷详情失败：exitId 为空");
                    throw new ArgumentException("exitId cannot be null or empty.", nameof(exitId));
                }

                _logger.LogInformation("开始获取钢卷详情，ExitId={ExitId}", exitId);

                var result = await _dashboardRepository.GetCoilDetailAsync(exitId);

                if (result == null)
                {
                    _logger.LogWarning("未查询到钢卷详情，ExitId={ExitId}", exitId);
                    return null;
                }

                _logger.LogInformation("钢卷详情查询成功，ExitId={ExitId}", exitId);
                return _mapper.Map<CoilDetailDto>(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取钢卷详情异常，ExitId={ExitId}", exitId);
                throw;
            }
        }




        // ------------------------------------------------------
        // dashboardSummary
        // ------------------------------------------------------
        public async Task<ApiResult<DashboardSummary>> PostSummaryAsync(DashboardRequestDtos input)
        {
            var summary = new DashboardSummary();
           
            try
            {
                _logger.LogInformation("开始获取仪表盘汇总数据：{PeriodType}", input.periodType);
                //var (start, end) = ResolveRange(input);
                var (start, end) = CommonFunction.ResolveRange(input);
                // 并行执行（正确写法）
                var task1 =await  GetDailyProductionAsync(start, end);
                var task2 = await GetCrewStatsAsync(start, end);
                var task3 = await GetSteelGradePieAsync(start, end);
                var task4 = await GetAreaDowntimeAsync(start, end);
                var task5 = await GetDailyDefectsAsync(start, end);
                var task6 = await GetDailyQualityRateAsync(start, end);

               // await Task.WhenAll(task1, task2, task3, task4, task5, task6);

                // 赋值
                summary.dailyProductionResults = task1;
                summary.crewStatResults = task2;
                summary.steelGradePieResults = task3;
                summary.areaDowntimeResults = task4;
                summary.dailyDefects = task5;
                summary.dailyQualityRates = task6;

                // ✅ 返回包装后的格式
                return new ApiResult<DashboardSummary>
                {
                    Data = summary
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取 DashboardSummary 异常");

                // ✅ 异常也返回统一格式
                return new ApiResult<DashboardSummary>
                {
                    Status = "error",
                    Message = ex.Message,
                    Code = 500,
                    Data = null
                };
            }
        }


        //private (DateTime start, DateTime end) ResolveRange(DashboardRequestDtos dashboardRequestDtos)
        //{
        //    DateTime today = DateTime.Now;
        //    if (dashboardRequestDtos.selectedDate.HasValue)
        //    {

        //        today = dashboardRequestDtos.selectedDate.Value;
        //    }
        //    switch (dashboardRequestDtos.periodType)
        //    {
        //        case "week":

        //            int delta = (int)today.DayOfWeek == 0 ? 6 : ((int)today.DayOfWeek - 1);
        //            var start = today.AddDays(-delta);
        //            var end = start.AddDays(6);
        //            return (start, end);
        //        case "month":
        //            var ms = new DateTime(today.Year, today.Month, 1);
        //            var me = ms.AddMonths(1).AddDays(-1);
        //            return (ms, me);
        //        case "custom":
        //            if (dashboardRequestDtos.customStart.HasValue && dashboardRequestDtos.customEnd.HasValue)
        //                return (dashboardRequestDtos.customStart.Value.Date, dashboardRequestDtos.customEnd.Value.Date);
        //            else
        //                return (today, today);
        //        default:
        //            return (today, today);
        //    }
        //}
    }
}