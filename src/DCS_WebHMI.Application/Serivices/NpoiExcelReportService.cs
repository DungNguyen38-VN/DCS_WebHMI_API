using DCS_WebHMI.Domain.MonthProduction;
using Microsoft.Extensions.Logging;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.IO;
using System.Threading.Tasks;

namespace DCS_WebHMI.Excel
{
    public class NpoiExcelReportService : IExcelReportService
    {
        private readonly IMonthProductionRepository _repo;
        private readonly ILogger<NpoiExcelReportService> _logger;

        public NpoiExcelReportService(
            IMonthProductionRepository repo,
            ILogger<NpoiExcelReportService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<byte[]> GenerateExcelAsync(DateTime start, DateTime end)
        {
            try
            {
                _logger.LogInformation("【Excel导出】开始生成月度报表 Excel，时间范围：{Start:yyyy-MM-dd} ~ {End:yyyy-MM-dd}", start, end);

                // 1. 获取数据
                var data = await _repo.GetMonthlySummaryAsync(start, end);
                if (data == null || data.CoilDetails == null || data.CoilDetails.Count == 0)
                {
                    _logger.LogWarning("【Excel导出】无数据可导出，时间范围：{Start:yyyy-MM-dd} ~ {End:yyyy-MM-dd}", start, end);
                    return Array.Empty<byte>();
                }

                _logger.LogInformation("【Excel导出】查询到 {Count} 条钢卷数据，开始生成 Excel", data.CoilDetails.Count);

                // 2. 创建 Excel
                IWorkbook wb = new XSSFWorkbook();
                var sheet = wb.CreateSheet("MonthReport");

                // 表头
                var header = sheet.CreateRow(0);
                header.CreateCell(0).SetCellValue("EXTID");
                header.CreateCell(1).SetCellValue("WIDTH");
                header.CreateCell(2).SetCellValue("WEIGHT");

                // 填充数据
                int row = 1;
                foreach (var c in data.CoilDetails)
                {
                    var r = sheet.CreateRow(row++);
                    r.CreateCell(0).SetCellValue(c.extId.ToString() ?? "");
                    r.CreateCell(1).SetCellValue(c.width?.ToString() ?? "");
                    r.CreateCell(2).SetCellValue(c.weight?.ToString() ?? "");
                }

                // 3. 转字节
                using var ms = new MemoryStream();
                wb.Write(ms);
                var bytes = ms.ToArray();

                _logger.LogInformation("【Excel导出】Excel 生成完成，文件大小：{Size} KB", bytes.Length / 1024);
                return bytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "【Excel导出】生成月度报表失败，时间范围：{Start:yyyy-MM-dd} ~ {End:yyyy-MM-dd}", start, end);
                throw; // 保持异常抛出，不中断流程
            }
        }
    }
}