// DCS_WebHMI.ReportGenerator/IReportGenerator.cs
using System.Threading.Tasks;
using System;
using System.Collections.Generic; 

namespace DCS_WebHMI.ReportGenerator
{
    /// <summary>
    /// 报表生成器接口
    /// </summary>
    public interface IReportGenerator
    {
        /// <summary>
        /// 支持的报表类型
        /// </summary>
        ReportType SupportedReportType { get; }

        /// <summary>
        /// 生成报表
        /// </summary>
        Task<ReportResult> GenerateAsync(ReportRequestBase request);

        /// <summary>
        /// 获取报表元数据
        /// </summary>
        Task<ReportMetadata> GetMetadataAsync();
    }

    /// <summary>
    /// 报表元数据
    /// </summary>
    public class ReportMetadata
    {
        public ReportType ReportType { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public List<ExportFormat> SupportedFormats { get; set; }
        public List<string> RequiredParameters { get; set; }
        public DateTime? LastUpdated { get; set; }
    }
}