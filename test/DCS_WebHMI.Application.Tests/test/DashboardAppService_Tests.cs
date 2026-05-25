using AutoMapper;
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Dashboard;
using DCS_WebHMI.Domain.Dashboard;
using DCS_WebHMI.Domain.Result;
using Microsoft.Extensions.Logging;
using Moq;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace DCS_WebHMI.Application.Tests.Dashboard
{
    /// <summary>
    /// DashboardAppService 单元测试
    /// 说明：
    /// - 纯 Mock 测试（不依赖 EF / DbContext）
    /// - Repository 返回 Result
    /// - AppService 负责 Map 成 DTO
    /// </summary>
    public class DashboardAppService_Tests
    {
        private readonly Mock<IDashboardRepository> _repoMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly DashboardAppService _service;

        public DashboardAppService_Tests()
        {
            _repoMock = new Mock<IDashboardRepository>();
            _mapperMock = new Mock<IMapper>();
            var loggerMock = new Mock<ILogger<DashboardAppService>>();

            // ✅ 创建被测试对象
            _service = new DashboardAppService(
                _repoMock.Object,
                _mapperMock.Object,
                loggerMock.Object
            );
        }

        #region Daily Production

        [Fact]
        public async Task GetDailyProductionAsync_Should_Return_Data()
        {
            // Arrange
            var repoResult = new List<DailyProductionResult>
            {
                new DailyProductionResult
                {
                    Day = new DateTime(2026, 4, 1),
                    TotalWeight = 800
                },
                new DailyProductionResult
                {
                    Day = new DateTime(2026, 4, 2),
                    TotalWeight = 900
                }
            };

            // ✅ Repository Mock（注意包含可选参数）
            _repoMock
                .Setup(r => r.GetDailyProductionAsync(
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(repoResult);

            // ✅ Mapper Mock（否则 result 会是 null）
            _mapperMock
                .Setup(m => m.Map<List<DailyProductionDto>>(repoResult))
                .Returns(repoResult.Select(r => new DailyProductionDto
                {
                    day = r.Day,
                    totalWeight = r.TotalWeight
                }).ToList());

            // Act
            var result = await _service.GetDailyProductionAsync(
                new DateTime(2026, 4, 1),
                new DateTime(2026, 4, 2));

            // Assert
            result.ShouldNotBeNull();
            result.Count.ShouldBe(2);
            result[0].totalWeight.ShouldBe(800);
            result[1].totalWeight.ShouldBe(900);
        }

        [Fact]
        public async Task GetDailyProductionAsync_Should_Return_Empty_List_When_No_Data()
        {
            // Arrange
            _repoMock
                .Setup(r => r.GetDailyProductionAsync(
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<DailyProductionResult>());

            _mapperMock
                .Setup(m => m.Map<List<DailyProductionDto>>(It.IsAny<List<DailyProductionResult>>()))
                .Returns(new List<DailyProductionDto>());

            // Act
            var result = await _service.GetDailyProductionAsync(
                DateTime.Today,
                DateTime.Today);

            // Assert
            result.ShouldNotBeNull();
            result.ShouldBeEmpty();
        }

        #endregion

        #region 示例：后续方法如何继续扩展（模板）

        /*
        [Fact]
        public async Task GetCrewStatsAsync_Should_Work()
        {
            var repoResult = new List<CrewStatResult>
            {
                new CrewStatResult { Crew = "A", TotalWeight = 1000 },
                new CrewStatResult { Crew = "B", TotalWeight = 800 }
            };

            _repoMock
                .Setup(r => r.GetCrewStatsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(repoResult);

            _mapperMock
                .Setup(m => m.Map<List<CrewStatDto>>(repoResult))
                .Returns(repoResult.Select(r => new CrewStatDto
                {
                    crew = r.Crew,
                    totalWeight = r.TotalWeight
                }).ToList());

            var result = await _service.GetCrewStatsAsync();

            result.Count.ShouldBe(2);
        }
        */

        #endregion
    }
}