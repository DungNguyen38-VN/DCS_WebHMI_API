// DCS_WebHMI.Application/Report/ReportAppService.cs
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DCS_WebHMI.ReportGenerator;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Services;
using DCS_WebHMI.Application.Contracts.Report;
using Volo.Abp.BackgroundJobs;

namespace DCS_WebHMI.Application.Report
{
    /// <summary>
    /// 报表应用服务
    /// </summary>
    [Authorize]
    public class ReportAppService : ApplicationService, IReportAppService
    {
        private readonly IReportGeneratorFactory _reportGeneratorFactory;

        public ReportAppService(IReportGeneratorFactory reportGeneratorFactory)
        {
            _reportGeneratorFactory = reportGeneratorFactory;
        }

        /// <summary>
        /// 获取所有可用的报表类型
        /// </summary>
        public async Task<List<ReportMetadataDto>> GetAvailableReportsAsync()
        {
            var metadata = _reportGeneratorFactory.GetAllReportMetadata();

            return ObjectMapper.Map<List<ReportMetadata>, List<ReportMetadataDto>>(metadata);
        }

        /// <summary>
        /// 生成报表
        /// </summary>
        public async Task<ReportResultDto> GenerateReportAsync(GenerateReportInput input)
        {
            var generator = _reportGeneratorFactory.GetGenerator(input.ReportType);

            var request = CreateRequest(input);
            var result = await generator.GenerateAsync(request);

            return ObjectMapper.Map<ReportResult, ReportResultDto>(result);
        }

        /// <summary>
        /// 异步生成报表（用于长时间运行的报表）
        /// </summary>
        public async Task<string> GenerateReportAsyncBackground(GenerateReportInput input)
        {
            var jobId = Guid.NewGuid().ToString();

            // 将任务加入后台队列
            await _backgroundJobManager.EnqueueAsync(new GenerateReportJobArgs
            {
                JobId = jobId,
                Input = input,
                UserId = CurrentUser.Id
            });

            return jobId;
        }

        /// <summary>
        /// 获取报表生成状态
        /// </summary>
        public async Task<ReportJobStatusDto> GetReportJobStatusAsync(string jobId)
        {
            // 从缓存或数据库获取任务状态
            var status = await _reportJobRepository.GetAsync(jobId);

            return new ReportJobStatusDto
            {
                JobId = jobId,
                Status = status.Status,
                Progress = status.Progress,
                Result = status.Result != null
                    ? ObjectMapper.Map<ReportResult, ReportResultDto>(status.Result)
                    : null
            };
        }

        private ReportRequestBase CreateRequest(GenerateReportInput input)
        {
            return input.ReportType switch
            {
                ReportType.DeviceStatus => new DeviceReportRequest
                {
                    Format = input.Format,
                    StartDate = input.StartDate,
                    EndDate = input.EndDate,
                    StatusFilter = input.DeviceStatusFilter,
                    ShowParameters = input.ShowDetails
                },
                ReportType.ProductionStatistics => new ProductionReportRequest
                {
                    Format = input.Format,
                    StartDate = input.StartDate,
                    EndDate = input.EndDate,
                    ProductionLineId = input.ProductionLineId,
                    GroupBy = input.GroupBy
                },
                _ => throw new NotSupportedException($"不支持的报表类型: {input.ReportType}")
            };
        }
    }
}