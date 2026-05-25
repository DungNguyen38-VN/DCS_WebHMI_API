using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Domain.MonthProduction;
using DCS_WebHMI.EntityFrameworkCore.PRDB;
using DCS_WebHMI.Excel;
using DCS_WebHMI.pdf;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.MonthProductions
{
    public class MonthReportAppService : ApplicationService, IMonthReportAppService
    {
        private readonly IMonthProductionRepository _repo;
        private readonly IPdfReportService _pdf;
        private readonly IExcelReportService _excel;
        private readonly ILogger<MonthReportAppService> _logger;

        public MonthReportAppService(
            IMonthProductionRepository repo,
            IPdfReportService pdf,
            IExcelReportService excel,
            ILogger<MonthReportAppService> logger)
        {
            _repo = repo;
            _pdf = pdf;
            _excel = excel;
            _logger = logger;
        }

        public async Task<ApiResult<MonthProductionSummary>> GetSummary(DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("开始获取月度生产汇总：开始时间={Start}，结束时间={End}", start, end);

                var result = await _repo.GetMonthlySummaryAsync(start, end);

                _logger.LogInformation("月度生产汇总查询完成");
                return new ApiResult<MonthProductionSummary>
                {
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取月度生产汇总异常");
                _logger.LogError(ex, "获取 DashboardSummary 异常");

                // ✅ 异常也返回统一格式
                return new ApiResult<MonthProductionSummary>
                {
                    Status = "error",
                    Message = ex.Message,
                    Code = 500,
                    Data = null
                };
            }
        }

        public async Task<ApiResult<PagedResultDto<HmiProdhAllDto>>> GetPaged(
            DateTime start, DateTime end, int page, int size)
        {
            try
            {
                _logger.LogInformation("开始分页查询月度钢卷数据：页码={Page}，条数={Size}，时间范围={Start}~{End}",
                    page, size, start, end);

                var result = await _repo.GetCoilsByMonthPagedAsync(start, end, page, size);

                _logger.LogInformation("分页查询完成，总条数：{TotalCount}", result.TotalCount);
                return new ApiResult<PagedResultDto<HmiProdhAllDto>>
                {
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "分页查询月度钢卷异常");
                return new ApiResult<PagedResultDto<HmiProdhAllDto>>
                {
                    Status = "error",
                    Message = ex.Message,
                    Code = 500,
                    Data = null
                };
            }
        }


        public async Task<ApiResult<List<HmiProdhAllDto>>> GetAll(
           DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("开始查询钢卷数据：时间范围={Start}~{End}",
                    start, end);

                var result = await _repo.GetAllCoilsByTimeAsync(start, end);

                _logger.LogInformation("分页查询完成，总条数：{Count}", result.Count);
                return new ApiResult<List<HmiProdhAllDto>>
                {
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查询月度钢卷异常");
                return new ApiResult<List<HmiProdhAllDto>>
                {
                    Status = "error",
                    Message = ex.Message,
                    Code = 500,
                    Data = null
                };
            }
        }

        public async Task<byte[]> ExportPdfAsync
            (DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("开始导出月度报告 PDF：{Start} ~ {End}", start, end);

                var bytes = await _pdf.GeneratePdfAsync(start, end);

                _logger.LogInformation("PDF 导出完成，文件大小：{Size} KB", bytes.Length / 1024);
                return bytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "导出 PDF 异常");
                throw;
            }
        }

        public async Task<byte[]> ExportExcelAsync(DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("开始导出月度报告 Excel：{Start} ~ {End}", start, end);

                var bytes = await _excel.GenerateExcelAsync(start, end);

                _logger.LogInformation("Excel 导出完成，文件大小：{Size} KB", bytes.Length / 1024);
                return bytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "导出 Excel 异常");
                throw;
            }
        }
    }
}