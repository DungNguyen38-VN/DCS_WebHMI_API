using DCS_WebHMI.Report.Models;
using DCS_WebHMI.Report.Template;
using Microsoft.Extensions.Logging;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DCS_WebHMI.Report;

public interface IExcelReportGenerator
{
    Task<byte[]> GenerateAsync(ReportData data);
}

public class ExcelReportGenerator : IExcelReportGenerator
{
    private readonly ILogger<ExcelReportGenerator> _logger;

    public ExcelReportGenerator(ILogger<ExcelReportGenerator> logger)
    {
        _logger = logger;
    }

    public async Task<byte[]> GenerateAsync(ReportData data)
    {
        try
        {
            using var ms = new MemoryStream();
            IWorkbook workbook = new XSSFWorkbook(); // 生成 .xlsx 格式

            var sheet = workbook.CreateSheet(data.Title ?? "Report");

            // 设置列宽
            sheet.SetColumnWidth(0, 20 * 256);

            // 创建样式
            var headerStyle = workbook.CreateCellStyle();
            var headerFont = workbook.CreateFont();
            headerFont.IsBold = true;
            headerFont.FontHeightInPoints = 11;
            headerStyle.SetFont(headerFont);
            headerStyle.Alignment = HorizontalAlignment.Center;
            headerStyle.FillForegroundColor = IndexedColors.Grey25Percent.Index;
            headerStyle.FillPattern = FillPattern.SolidForeground;

            // 处理表格数据
            if (data.DataSource is IEnumerable<object> enumerable)
            {
                var dataList = enumerable.ToList();
                if (dataList.Any())
                {
                    var properties = dataList.First().GetType().GetProperties();

                    // 创建表头
                    var headerRow = sheet.CreateRow(0);
                    for (int i = 0; i < properties.Length; i++)
                    {
                        var cell = headerRow.CreateCell(i);
                        cell.SetCellValue(properties[i].Name);
                        cell.CellStyle = headerStyle;
                    }

                    // 填充数据
                    int rowIndex = 1;
                    foreach (var item in dataList)
                    {
                        var row = sheet.CreateRow(rowIndex++);
                        for (int i = 0; i < properties.Length; i++)
                        {
                            var value = properties[i].GetValue(item);
                            var cell = row.CreateCell(i);

                            switch (value)
                            {
                                case int intValue:
                                    cell.SetCellValue(intValue);
                                    break;
                                case double doubleValue:
                                    cell.SetCellValue(doubleValue);
                                    break;
                                case decimal decimalValue:
                                    cell.SetCellValue((double)decimalValue);
                                    break;
                                case DateTime dateTime:
                                    cell.SetCellValue(dateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                    break;
                                default:
                                    cell.SetCellValue(value?.ToString() ?? string.Empty);
                                    break;
                            }
                        }
                    }

                    // 自动调整列宽
                    for (int i = 0; i < properties.Length; i++)
                    {
                        sheet.AutoSizeColumn(i);
                    }
                }
            }

            await Task.Run(() => workbook.Write(ms));
            return ms.ToArray();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate Excel report");
            throw;
        }
    }
}