using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Domain.Entities;
using DCS_WebHMI.EntityFrameworkCore;
using DCS_WebHMI.MV;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using System.Threading.Tasks;
using Xunit;

namespace DCS_WebHMI.Application.Tests.MV
{
    public class MvAppService_Tests : DCS_WebHMIApplicationTestBase<DCS_WebHMIApplicationTestModule>
    {
        private readonly IMVAppService _mvAppService;

        public MvAppService_Tests()
        {
            _mvAppService = GetRequiredService<IMVAppService>();
        }

        [Fact]
        public async Task Should_Get_Coil_Options()
        {
            var options = await _mvAppService.GetCoilOptionsAsync("test", 10);
            options.ShouldNotBeNull();
        }


        //[Fact]
        //public async Task Should_Get_Coil_Basic_Info()
        //{
        //    using (var scope = ServiceProvider.CreateScope())
        //    {
        //        var db = scope.ServiceProvider
        //            .GetRequiredService<DCS_WebHMIDbContext>(); // ✅ 用真实 DbContext

        //        db.MVCoils.Add(new MVCoil
        //        {
        //            ExitCoilId = "EXCOIL001",
        //            Width = 1200
        //        });

        //        await db.SaveChangesAsync();
        //    }

        //    var info = await _mvAppService.GetCoilBasicInfoAsync("EXCOIL001");

        //    info.ShouldNotBeNull();   // ✅ 现在一定成立
        //}

        [Fact]
        public async Task Should_Get_Measurement_Options()
        {
            var options = await _mvAppService.GetMeasurementOptionsAsync(true);
            options.ShouldNotBeNull();
        }

        [Fact]
        public async Task Should_Get_Measurement_Series()
        {
            var series = await _mvAppService.GetMeasurementSeriesAsync("EXCOIL001", new[] { "Thickness" });
            series.ShouldNotBeNull();
        }
    }
}