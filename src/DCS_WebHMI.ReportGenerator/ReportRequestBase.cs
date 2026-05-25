// DCS_WebHMI.ReportGenerator/Dtos/ReportRequestBase.cs
using System;
using System.Collections.Generic;
//using DCS_WebHMI.Domain.Shared.Device;
namespace DCS_WebHMI.ReportGenerator
{
    /// <summary>
    /// 报表请求基类
    /// </summary>
    public abstract class ReportRequestBase
    {
        /// <summary>
        /// 报表类型
        /// </summary>
        public abstract ReportType ReportType { get; }

        /// <summary>
        /// 导出格式
        /// </summary>
        public ExportFormat Format { get; set; } = ExportFormat.Pdf;

        /// <summary>
        /// 开始日期
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 是否包含图表
        /// </summary>
        public bool IncludeCharts { get; set; } = true;

        /// <summary>
        /// 报表语言
        /// </summary>
        public string Language { get; set; } = "zh-CN";
    }

    /// <summary>
    /// 设备报表请求
    /// </summary>
    public class DeviceReportRequest : ReportRequestBase
    {
        public override ReportType ReportType => ReportType.DeviceStatus;

        /// <summary>
        /// 设备状态过滤
        /// </summary>
        public DeviceStatus? StatusFilter { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        public string DeviceType { get; set; }

        /// <summary>
        /// 是否显示详细参数
        /// </summary>
        public bool ShowParameters { get; set; }
    }

    /// <summary>
    /// 生产报表请求
    /// </summary>
    public class ProductionReportRequest : ReportRequestBase
    {
        public override ReportType ReportType => ReportType.ProductionStatistics;

        /// <summary>
        /// 生产线ID
        /// </summary>
        public Guid? ProductionLineId { get; set; }

        /// <summary>
        /// 统计维度（小时、天、周、月）
        /// </summary>
        public string GroupBy { get; set; } = "Day";

        /// <summary>
        /// 产品类型
        /// </summary>
        public string ProductType { get; set; }
    }

    /// <summary>
    /// 报表结果
    /// </summary>
    public class ReportResult
    {
        public ReportType ReportType { get; set; }
        public ExportFormat Format { get; set; }
        public byte[] FileContent { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
        public DateTime GeneratedAt { get; set; }
        public long FileSize => FileContent?.Length ?? 0;
        public bool Success { get; set; } = true;
        public string ErrorMessage { get; set; }
        public ReportStatistics Statistics { get; set; }
    }

    /// <summary>
    /// 报表统计信息
    /// </summary>
    public class ReportStatistics
    {
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public TimeSpan GenerationTime { get; set; }
        public Dictionary<string, object> Summary { get; set; }
    }
}