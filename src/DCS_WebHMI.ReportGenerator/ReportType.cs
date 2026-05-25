// DCS_WebHMI.ReportGenerator/ReportType.cs
using System.ComponentModel;

namespace DCS_WebHMI.ReportGenerator
{
    /// <summary>
    /// 报表类型枚举
    /// </summary>
    public enum ReportType
    {
        [Description("设备状态报表")]
        DeviceStatus = 1,

        [Description("生产统计报表")]
        ProductionStatistics = 2,

        [Description("维护记录报表")]
        MaintenanceRecords = 3,

        [Description("仪表盘报表")]
        Dashboard = 4,

        [Description("报警历史报表")]
        AlarmHistory = 5,

        [Description("能耗分析报表")]
        EnergyAnalysis = 6,

        [Description("操作日志报表")]
        OperationLogs = 7,

        [Description("性能分析报表")]
        PerformanceAnalysis = 8
    }

    /// <summary>
    /// 导出格式枚举
    /// </summary>
    public enum ExportFormat
    {
        [Description("PDF")]
        Pdf = 1,

        [Description("Excel")]
        Excel = 2,

        [Description("CSV")]
        Csv = 3,

        [Description("Word")]
        Word = 4,
        [Description("XML")]
        XML =5
    }
}