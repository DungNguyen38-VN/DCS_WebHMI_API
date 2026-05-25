// DCS_WebHMI.ReportGenerator/ReportGeneratorBase.cs
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DCS_WebHMI.ReportGenerator
{
    /// <summary>
    /// 报表生成器基类
    /// </summary>
    public abstract class ReportGeneratorBase : IReportGenerator
    {
        protected readonly ILogger<ReportGeneratorBase> _logger;
        protected readonly IPdfExporter _pdfExporter;
        protected readonly IExcelExporter _excelExporter;
        protected readonly ICsvExporter _csvExporter;

        protected ReportGeneratorBase(
            ILogger<ReportGeneratorBase> logger,
            IPdfExporter pdfExporter,
            IExcelExporter excelExporter,
            ICsvExporter csvExporter)
        {
            _logger = logger;
            _pdfExporter = pdfExporter;
            _excelExporter = excelExporter;
            _csvExporter = csvExporter;
        }

        public abstract ReportType SupportedReportType { get; }

        public async Task<ReportResult> GenerateAsync(ReportRequestBase request)
        {
            try
            {
                _logger.LogInformation($"开始生成报表: {SupportedReportType}, 格式: {request.Format}");

                // 验证请求
                await ValidateRequestAsync(request);

                // 获取报表数据
                var data = await GetReportDataAsync(request);

                // 根据导出格式生成报表
                var result = await ExportAsync(request.Format, data, request);

                _logger.LogInformation($"报表生成成功: {SupportedReportType}");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"报表生成失败: {SupportedReportType}");
                throw new BusinessException($"报表生成失败: {ex.Message}");
            }
        }

        public abstract Task<ReportMetadata> GetMetadataAsync();

        protected abstract Task ValidateRequestAsync(ReportRequestBase request);

        protected abstract Task<object> GetReportDataAsync(ReportRequestBase request);

        protected virtual async Task<ReportResult> ExportAsync(
            ExportFormat format,
            object data,
            ReportRequestBase request)
        {
            var result = new ReportResult
            {
                ReportType = SupportedReportType,
                Format = format,
                GeneratedAt = DateTime.UtcNow
            };

            switch (format)
            {
                case ExportFormat.Pdf:
                    result.FileContent = await _pdfExporter.ExportAsync(data, request);
                    result.ContentType = "application/pdf";
                    result.FileExtension = ".pdf";
                    break;

                case ExportFormat.Excel:
                    result.FileContent = await _excelExporter.ExportAsync(data, request);
                    result.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    result.FileExtension = ".xlsx";
                    break;

                case ExportFormat.Csv:
                    result.FileContent = await _csvExporter.ExportAsync(data, request);
                    result.ContentType = "text/csv";
                    result.FileExtension = ".csv";
                    break;

                default:
                    throw new NotSupportedException($"不支持的导出格式: {format}");
            }

            // 生成文件名
            result.FileName = $"{SupportedReportType}_{DateTime.Now:yyyyMMddHHmmss}{result.FileExtension}";

            return result;
        }
    }
}