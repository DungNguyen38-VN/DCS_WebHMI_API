using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Application.RollReport;
using Shouldly;
using System;
using System.Threading.Tasks;
using Xunit;

namespace DCS_WebHMI.Application.Tests.RollReport
{
    public class RollReportAppService_Tests : DCS_WebHMIApplicationTestBase<DCS_WebHMIApplicationTestModule>
    {
        private readonly IRollReportAppService _rollReportAppService;

        public RollReportAppService_Tests()
        {
            _rollReportAppService = GetRequiredService<IRollReportAppService>();
        }

        [Fact]
        public async Task Should_Get_Roll_History_Paged()
        {
            var start = DateTime.Now.AddDays(-7);
            var end = DateTime.Now;
            var result = await _rollReportAppService.GetRollHistoryPagedAsync(start, end, pageIndex: 0, pageSize: 10);

            result.ShouldNotBeNull();
            result.items.ShouldNotBeNull();
        }

        [Fact]
        public async Task Should_Get_All_Roll_Ids()
        {
            var ids = await _rollReportAppService.GetAllRollIdsAsync("test", 10);
            ids.ShouldNotBeNull();
        }

        [Fact]
        public async Task Should_Get_History_For_Month()
        {
            var month = new DateTime(2026, 4, 1);
            var list = await _rollReportAppService.GetHistoryForMonthAsync(month);
            list.ShouldNotBeNull();
        }
    }
}