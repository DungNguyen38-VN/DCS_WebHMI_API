// DCS_WebHMI.ReportGenerator/Exporters/IPdfExporter.cs
using System.Threading.Tasks;

namespace DCS_WebHMI.ReportGenerator
{
    /// <summary>
    /// PDF导出器接口
    /// </summary>
    public interface IPdfExporter
    {
        Task<byte[]> ExportAsync(object data, ReportRequestBase request);
    }

    /// <summary>
    /// Excel导出器接口
    /// </summary>
    public interface IExcelExporter
    {
        Task<byte[]> ExportAsync(object data, ReportRequestBase request);
    }

    /// <summary>
    /// CSV导出器接口
    /// </summary>
    public interface ICsvExporter
    {
        Task<byte[]> ExportAsync(object data, ReportRequestBase request);
    }
}