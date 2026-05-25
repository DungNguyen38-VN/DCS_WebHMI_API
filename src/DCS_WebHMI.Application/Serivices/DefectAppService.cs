using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using DCS_WebHMI.Defect;
using DCS_WebHMI.Domain.Defect;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI.Application.Defect
{
    public class DefectAppService : ApplicationService, IDefectAppService
    {
        private readonly IDefectRepository _repo;
        private readonly ILogger<DefectAppService> _logger;

        public DefectAppService(
            IDefectRepository repo,
            ILogger<DefectAppService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<PagedResult<DefectDto>> GetDefectsAsync(DefectQuery query)
        {
            try
            {
                _logger.LogInformation("开始查询缺陷列表（分页），Coil={Coil}",
                    query.coil);

                var result = await _repo.GetDefectsAsync(query);

                _logger.LogInformation("缺陷列表查询完成，总条数：{TotalCount}", result.totalCount);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查询缺陷列表异常");
                throw;
            }
        }

        public async Task<IList<DefectDto>> GetByCoilAsync(string coil, DateTime? start, DateTime? end)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(coil))
                {
                    _logger.LogWarning("根据钢卷查询缺陷：Coil 编号为空");
                    return new List<DefectDto>();
                }

                _logger.LogInformation("开始根据钢卷查询缺陷，Coil={Coil}, 开始时间={Start}, 结束时间={End}",
                    coil, start, end);

                var result = await _repo.GetDefectsByCoilAsync(coil, start, end);

                _logger.LogInformation("根据钢卷查询缺陷完成，共 {Count} 条", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "根据钢卷查询缺陷异常，Coil={Coil}", coil);
                throw;
            }
        }

        public async Task<IList<string>> GetRecentCoilOptionsAsync(string keyword, int take)
        {
            try
            {
                _logger.LogInformation("开始获取最近钢卷下拉选项，关键词={Keyword}, 条数={Take}", keyword, take);

                var result = await _repo.GetRecentCoilOptionsAsync(keyword, take);

                _logger.LogInformation("获取钢卷下拉选项完成，共 {Count} 条", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取最近钢卷选项异常");
                throw;
            }
        }
    }
}