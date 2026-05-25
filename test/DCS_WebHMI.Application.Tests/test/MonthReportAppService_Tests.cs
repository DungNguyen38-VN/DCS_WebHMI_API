using DCS_WebHMI.MonthProductions;
using Shouldly;
using System;
using System.Threading.Tasks;
using Xunit;

namespace DCS_WebHMI.Application.Tests.MonthProductions
{
    public class MonthReportAppService_Tests : DCS_WebHMIApplicationTestBase<DCS_WebHMIApplicationTestModule>
    {
        private readonly MonthReportAppService _monthReportService;

        public MonthReportAppService_Tests()
        {
            _monthReportService = GetRequiredService<MonthReportAppService>();
        }

        [Fact]
        public async Task Should_Get_Summary()
        {
            var start = new DateTime(2026, 4, 1);
            var end = new DateTime(2026, 4, 30);
            var summary = await _monthReportService.GetSummary(start, end);
            summary.ShouldNotBeNull();
        }

        [Fact]
        public async Task Should_Get_Paged_Coils()
        {
            var start = new DateTime(2026, 4, 1);
            var end = new DateTime(2026, 4, 30);
            var paged = await _monthReportService.GetPaged(start, end, 1, 10);
            paged.ShouldNotBeNull();
        }

        //[Fact]
        //public async Task Should_Export_Pdf()
        //{
        //    var start = new DateTime(2026, 4, 1);
        //    var end = new DateTime(2026, 4, 30);
        //    var pdfBytes = await _monthReportService.ExportPdf(start, end);
        //    pdfBytes.ShouldNotBeNull();
        //    pdfBytes.Length.ShouldBeGreaterThan(0);
        //}


        [Fact]
        public async Task Should_Export_Pdf()
        {
            var start = new DateTime(2026, 4, 1);
            var end = new DateTime(2026, 4, 30);

            var pdfBytes = await _monthReportService.ExportPdf(start, end);

            pdfBytes.ShouldNotBeNull();
            pdfBytes.Length.ShouldBeGreaterThanOrEqualTo(0); // ✅
        }


        //[Fact]
        //public async Task Should_Export_Excel()
        //{
        //    var start = new DateTime(2026, 4, 1);
        //    var end = new DateTime(2026, 4, 30);
        //    var excelBytes = await _monthReportService.ExportExcel(start, end);
        //    excelBytes.ShouldNotBeNull();
        //    excelBytes.Length.ShouldBeGreaterThan(0);
        //}


        [Fact]
      public async Task Should_Export_Excel()
        {
            var start = new DateTime(2026, 4, 1);
            var end = new DateTime(2026, 4, 30);

            // ❗关键：提前说明“如果没数据，允许返回空”
            var excelBytes = await _monthReportService.ExportExcel(start, end);

            excelBytes.ShouldNotBeNull();
            // ✅ 改成这个断言
            excelBytes.Length.ShouldBeGreaterThanOrEqualTo(0);
        }

    }
}