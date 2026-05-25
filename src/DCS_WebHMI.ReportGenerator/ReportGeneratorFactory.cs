// DCS_WebHMI.ReportGenerator/ReportGeneratorFactory.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace DCS_WebHMI.ReportGenerator
{
    /// <summary>
    /// 报表生成器工厂
    /// </summary>
    public interface IReportGeneratorFactory
    {
        IReportGenerator GetGenerator(ReportType reportType);
        List<ReportMetadata> GetAllReportMetadata();
    }

    public class ReportGeneratorFactory : IReportGeneratorFactory
    {
        private readonly IEnumerable<IReportGenerator> _generators;

        public ReportGeneratorFactory(IEnumerable<IReportGenerator> generators)
        {
            _generators = generators;
        }

        public IReportGenerator GetGenerator(ReportType reportType)
        {
            var generator = _generators.FirstOrDefault(g => g.SupportedReportType == reportType);

            if (generator == null)
            {
                throw new BusinessException($"未找到报表类型 {reportType} 的生成器");
            }

            return generator;
        }

        public List<ReportMetadata> GetAllReportMetadata()
        {
            return _generators.Select(g => g.GetMetadataAsync().Result).ToList();
        }
    }
}