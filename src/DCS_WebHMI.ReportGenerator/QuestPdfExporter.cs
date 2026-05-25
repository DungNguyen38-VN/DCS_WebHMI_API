// DCS_WebHMI.ReportGenerator/Exporters/Pdf/QuestPdfExporter.cs
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.IO;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace DCS_WebHMI.ReportGenerator.Exporters.Pdf
{
    public class QuestPdfExporter : IPdfExporter
    {
        private readonly ReportGeneratorOptions _options;

        public QuestPdfExporter(IOptions<ReportGeneratorOptions> options)
        {
            _options = options.Value;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<byte[]> ExportAsync(object data, ReportRequestBase request)
        {
            return await Task.Run(() =>
            {
                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        ConfigurePage(page, request);

                        page.Content().Column(column =>
                        {
                            RenderHeader(column, data);
                            RenderSummary(column, data);
                            RenderStatistics(column, data);
                            RenderDetailTable(column, data);
                            RenderFooter(column, data);
                        });
                    });
                });

                return document.GeneratePdf();
            });
        }

        private void ConfigurePage(PageDescriptor page, ReportRequestBase request)
        {
            page.Size(PageSize.A4);
            page.Margin(2, Unit.Centimetre);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));
        }

        private void RenderHeader(ColumnDescriptor column, object data)
        {
            dynamic reportData = data;

            column.Item().Row(row =>
            {
                row.RelativeColumn(1).Text(reportData.CompanyName)
                    .FontSize(16)
                    .Bold()
                    .FontColor(Colors.Blue.Darken2);

                row.RelativeColumn(1).AlignRight()
                    .Text($"生成时间: {reportData.GeneratedAt:yyyy-MM-dd HH:mm:ss}")
                    .FontSize(8);
            });

            column.Item().PaddingBottom(10);

            column.Item().Row(row =>
            {
                row.RelativeColumn(1).Text(reportData.ReportTitle)
                    .FontSize(20)
                    .Bold()
                    .AlignCenter();
            });

            column.Item().PaddingBottom(5);

            column.Item().Row(row =>
            {
                row.RelativeColumn(1).Text($"报表周期: {reportData.ReportPeriod}")
                    .FontSize(10)
                    .AlignCenter();
            });

            column.Item().PaddingBottom(20);
        }

        private void RenderSummary(ColumnDescriptor column, object data)
        {
            dynamic reportData = data;
            var stats = reportData.Statistics;

            column.Item().Row(row =>
            {
                row.RelativeColumn(1).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(summary =>
                {
                    summary.Item().Text("设备总数").FontSize(12).Bold();
                    summary.Item().Text($"{stats.TotalDevices}").FontSize(24).Bold().FontColor(Colors.Blue.Medium);
                });

                row.RelativeColumn(1).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(summary =>
                {
                    summary.Item().Text("运行中").FontSize(12).Bold();
                    summary.Item().Text($"{stats.RunningDevices}").FontSize(24).Bold().FontColor(Colors.Green.Medium);
                });

                row.RelativeColumn(1).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(summary =>
                {
                    summary.Item().Text("故障").FontSize(12).Bold();
                    summary.Item().Text($"{stats.ErrorDevices}").FontSize(24).Bold().FontColor(Colors.Red.Medium);
                });
            });

            column.Item().PaddingBottom(20);
        }

        private void RenderStatistics(ColumnDescriptor column, object data)
        {
            dynamic reportData = data;
            var stats = reportData.Statistics;

            column.Item().Text("统计摘要").FontSize(14).Bold().PaddingBottom(5);

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(1);
                });

                // 统计行
                table.Cell().BorderBottom(1).Padding(5).Text("总运行时长（小时）").Bold();
                table.Cell().BorderBottom(1).Padding(5).Text($"{stats.TotalRunningHours:F2}");

                table.Cell().BorderBottom(1).Padding(5).Text("平均运行时（小时/设备）").Bold();
                table.Cell().BorderBottom(1).Padding(5).Text($"{stats.AverageRunningHours:F2}");

                table.Cell().BorderBottom(1).Padding(5).Text("设备在线率").Bold();
                table.Cell().BorderBottom(1).Padding(5).Text($"{stats.RunningDevices}/{stats.TotalDevices}");
            });

            column.Item().PaddingBottom(20);
        }

        private void RenderDetailTable(ColumnDescriptor column, object data)
        {
            dynamic reportData = data;

            column.Item().Text("设备明细").FontSize(14).Bold().PaddingBottom(5);

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                });

                // 表头
                table.Header(header =>
                {
                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("设备名称").Bold();
                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("序列号").Bold();
                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("状态").Bold();
                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("型号").Bold();
                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("运行时长(h)").Bold();
                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("最后启动").Bold();
                });

                // 数据行
                foreach (var device in reportData.Devices)
                {
                    table.Cell().Padding(5).Text(device.Name);
                    table.Cell().Padding(5).Text(device.SerialNumber);
                    table.Cell().Padding(5).Text(device.StatusName);
                    table.Cell().Padding(5).Text(device.Model ?? "N/A");
                    table.Cell().Padding(5).Text($"{device.RunningHours:F1}");
                    table.Cell().Padding(5).Text(device.LastStartTime?.ToString("yyyy-MM-dd") ?? "N/A");
                }
            });
        }

        private void RenderFooter(ColumnDescriptor column, object data)
        {
            dynamic reportData = data;

            column.Item().PaddingTop(30).AlignCenter().Text($"第 {{page}} 页 / 共 {{totalPages}} 页")
                .FontSize(8)
                .FontColor(Colors.Grey.Medium);
        }
    }
}