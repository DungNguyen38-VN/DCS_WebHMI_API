// DCS_WebHMI.HttpApi/Controllers/ADHController.cs
using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Application.Contracts.Shared.Mapping;
using DCS_WebHMI.EntityFrameworkCore.ADH;
using DCS_WebHMI.Cache.ADH;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace DCS_WebHMI.HttpApi.Controllers
{
    [Route("api/adh")]
    public class ADHController : AbpController
    {
        private readonly IADHMVRepository _adhRepository;

        public ADHController(IADHMVRepository adhRepository)
        {
            _adhRepository = adhRepository;
        }

        /// <summary>
        /// 获取所有位置列表
        /// </summary>
        [HttpGet("positions")]
        public async Task<List<PositionOptionDto>> GetPositions()
        {
            return await _adhRepository.GetAllPositionsAsync();
        }

        /// <summary>
        /// 获取指定位置的测量值列表（带优先级标注）
        /// </summary>
        [HttpGet("measurements/{positionName}")]
        public async Task<List<MeasurementOptionDto>> GetMeasurements(string positionName)
        {
            return await _adhRepository.GetMeasurementValuesByPositionAsync(positionName);
        }

        /// <summary>
        /// 智能查询接口（自动优化常用/低频点）
        /// </summary>
        [HttpPost("intelligent-query")]
        public async Task<IntelligentQueryResponseDto> IntelligentQuery([FromBody] IntelligentQueryRequestDto request)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // 计算目标点数
            int targetPoints = CalculateTargetPoints(request.ScreenWidth ?? 1920);

            // 分离常用点和低频点
            var (common, rare) = SplitByUsage(request.MeasurementNames);

            // 执行查询
            var data = await _adhRepository.GetMeasurementDataIntelligentAsync(
                request.ExCoilId,
                request.MeasurementNames,
                request.StartLength,
                request.EndLength,
                targetPoints);

            stopwatch.Stop();

            return new IntelligentQueryResponseDto
            {
                ExCoilId = request.ExCoilId,
                StartLength = request.StartLength,
                EndLength = request.EndLength,
                Series = data,
                Performance = new QueryPerformanceInfo
                {
                    ElapsedMilliseconds = stopwatch.ElapsedMilliseconds,
                    CommonCount = common.Count,
                    RareCount = rare.Count,
                    TotalPointsReturned = data.Sum(s => s.points.Count)
                }
            };
        }

        /// <summary>
        /// 获取钢卷摘要信息
        /// </summary>
        [HttpGet("coil-summary/{exCoilId}")]
        public async Task<CoilSummaryDto> GetCoilSummary(string exCoilId)
        {
            return await _adhRepository.GetCoilSummaryAsync(exCoilId);
        }

        /// <summary>
        /// 预加载常用数据（用于缓存预热）
        /// </summary>
        [HttpPost("preload/{exCoilId}")]
        public async Task PreloadData(string exCoilId, [FromBody] List<string> measurementNames)
        {
            await _adhRepository.PreloadCommonMeasurementsAsync(exCoilId, measurementNames);
        }

        private int CalculateTargetPoints(int screenWidth)
        {
            // ECharts 性能优化：根据屏幕宽度动态调整点数
            return Math.Clamp(screenWidth / 2, 500, 2000);
        }

        private (List<string> common, List<string> rare) SplitByUsage(List<string> measurementNames)
        {
            var common = new List<string>();
            var rare = new List<string>();

            foreach (var name in measurementNames)
            {
                if (ADHMeasurementConfigManager.IsCommonlyUsed(name))
                    common.Add(name);
                else
                    rare.Add(name);
            }

            return (common, rare);
        }
    }
}