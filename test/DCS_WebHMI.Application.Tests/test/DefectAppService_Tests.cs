using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Application.Defect;
using DCS_WebHMI.Defect;
using Shouldly;
using System;
using System.Threading.Tasks;
using Xunit;

namespace DCS_WebHMI.Application.Tests.Defect
{
    public class DefectAppService_Tests : DCS_WebHMIApplicationTestBase<DCS_WebHMIApplicationTestModule>
    {
        private readonly IDefectAppService _defectAppService;

        public DefectAppService_Tests()
        {
            _defectAppService = GetRequiredService<IDefectAppService>();
        }

        [Fact]
        public async Task Should_Get_Defects_By_Query()
        {
            var query = new DefectQuery
            {
                startTime = DateTime.Now.AddDays(-30),
                endTime = DateTime.Now,
                pageIndex = 0,
                pageSize = 10
            };
            var result = await _defectAppService.GetDefectsAsync(query);
            result.ShouldNotBeNull();
        }

        [Fact]
        public async Task Should_Get_Defects_By_Coil()
        {
            var list = await _defectAppService.GetByCoilAsync("COIL001", null, null);
            list.ShouldNotBeNull();
        }

        [Fact]
        public async Task Should_Get_Recent_Coil_Options()
        {
            var options = await _defectAppService.GetRecentCoilOptionsAsync("test", 10);
            options.ShouldNotBeNull();
        }
    }
}