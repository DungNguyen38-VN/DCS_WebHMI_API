using DCS_WebHMI.Domain.MonthProduction;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Threading.Tasks;

namespace DCS_WebHMI.pdf
{
    public class QuestPdfReportService : IPdfReportService
    {
        private readonly IMonthProductionRepository _repo;
        private readonly ILogger<QuestPdfReportService> _logger;

        public QuestPdfReportService(IMonthProductionRepository repo, ILogger<QuestPdfReportService> logger)
        {
            _repo = repo;
            _logger = logger;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<byte[]> GeneratePdfAsync(DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("【PDF导出】开始生成月度生产报表，时间范围：{Start:yyyy-MM-dd} ~ {End:yyyy-MM-dd}", start, end);

                // 1. 获取数据
                var result = await _repo.GetMonthlySummaryAsync(start, end);

                // 空数据判断
                if (result == null || result.CoilDetails == null || result.CoilDetails.Count == 0)
                {
                    _logger.LogWarning("【PDF导出】无数据可生成PDF，时间范围：{Start:yyyy-MM-dd} ~ {End:yyyy-MM-dd}", start, end);
                    return Array.Empty<byte>();
                }

                _logger.LogInformation("【PDF导出】共加载 {Count} 条钢卷数据，开始生成PDF", result.CoilDetails.Count);

                // 2. 生成文档
                var doc = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Margin(20);

                        page.Header().Text("Monthly Production Report")
                            .FontSize(22).Bold().AlignCenter();

                        page.Content().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(90);
                                c.RelativeColumn();
                                c.RelativeColumn();
                            });

                            table.Header(h =>
                            {
                                h.Cell().Text("EXTID").Bold();
                                h.Cell().Text("WIDTH");
                                h.Cell().Text("WEIGHT");
                            });

                            foreach (var row in result.CoilDetails)
                            {
                                table.Cell().Text(row.extId);
                                table.Cell().Text(row.width?.ToString("F2"));
                                table.Cell().Text(row.weight?.ToString("F2"));
                            }
                        });

                        page.Footer().AlignCenter().Text(txt =>
                        {
                            txt.Span("Generated at: ");
                            txt.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                        });
                    });
                });

                var pdfBytes = doc.GeneratePdf();

                _logger.LogInformation("【PDF导出】PDF生成完成，文件大小：{Size} KB", pdfBytes.Length / 1024);
                return pdfBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "【PDF导出】生成月度报表失败，时间范围：{Start:yyyy-MM-dd} ~ {End:yyyy-MM-dd}", start, end);
                throw;
            }
        }
    }
}