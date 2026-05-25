// DCS_WebHMI.ReportGenerator/Reports/DeviceReportGenerator.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DCS_WebHMI.Domain.Device;
using Microsoft.Extensions.Logging;
using DCS_WebHMI.Domain.Repositories;
using DCS_WebHMI.Domain.Entities;

namespace DCS_WebHMI.ReportGenerator.Reports
{
    /// <summary>
    /// 设备报表生成器
    /// </summary>
    public class DeviceReportGenerator : ReportGeneratorBase
    {
        private readonly IDeviceRepository _deviceRepository;
        private readonly IDeviceTypeRepository _deviceTypeRepository;

        public DeviceReportGenerator(
            ILogger<DeviceReportGenerator> logger,
            IPdfExporter pdfExporter,
            IExcelExporter excelExporter,
            ICsvExporter csvExporter,
            IDeviceRepository deviceRepository,
            IDeviceTypeRepository deviceTypeRepository)
            : base(logger, pdfExporter, excelExporter, csvExporter)
        {
            _deviceRepository = deviceRepository;
            _deviceTypeRepository = deviceTypeRepository;
        }

        public override ReportType SupportedReportType => ReportType.DeviceStatus;

        protected override async Task ValidateRequestAsync(ReportRequestBase request)
        {
            var deviceRequest = request as DeviceReportRequest;
            if (deviceRequest == null)
            {
                throw new ArgumentException("无效的报表请求类型");
            }

            // 验证日期范围
            if (deviceRequest.StartDate.HasValue && deviceRequest.EndDate.HasValue)
            {
                if (deviceRequest.StartDate > deviceRequest.EndDate)
                {
                    throw new BusinessException("开始日期不能大于结束日期");
                }

                var days = (deviceRequest.EndDate.Value - deviceRequest.StartDate.Value).TotalDays;
                if (days > 365)
                {
                    throw new BusinessException("报表时间范围不能超过365天");
                }
            }
        }

        protected override async Task<object> GetReportDataAsync(ReportRequestBase request)
        {
            var deviceRequest = request as DeviceReportRequest;

            // 获取设备数据
            var devices = await _deviceRepository.GetPagedListAsync(
                filter: null,
                status: deviceRequest.StatusFilter,
                skipCount: 0,
                maxResultCount: 10000
            );

            // 获取设备类型
            var deviceTypes = await _deviceTypeRepository.GetListAsync();

            // 统计数据
            var statistics = new
            {
                TotalDevices = devices.TotalCount,
                ByStatus = devices.Devices.GroupBy(d => d.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() }),
                ByType = devices.Devices.GroupBy(d => d.Model)
                    .Select(g => new { Type = g.Key, Count = g.Count() }),
                RunningDevices = devices.Devices.Count(d => d.Status == DeviceStatus.Running),
                StoppedDevices = devices.Devices.Count(d => d.Status == DeviceStatus.Stopped),
                ErrorDevices = devices.Devices.Count(d => d.Status == DeviceStatus.Error),
                MaintenanceDevices = devices.Devices.Count(d => d.Status == DeviceStatus.Maintenance),
                TotalRunningHours = devices.Devices.Sum(d => d.TotalRunningSeconds) / 3600.0,
                AverageRunningHours = devices.Devices.Any()
                    ? devices.Devices.Average(d => d.TotalRunningSeconds) / 3600.0
                    : 0
            };

            // 准备报表数据
            return new
            {
                Request = deviceRequest,
                Statistics = statistics,
                Devices = devices.Devices.Select(d => new
                {
                    d.Id,
                    d.Name,
                    d.SerialNumber,
                    d.Status,
                    StatusName = d.Status.ToString(),
                    d.Model,
                    d.FirmwareVersion,
                    d.LastStartTime,
                    d.LastStopTime,
                    RunningHours = d.TotalRunningSeconds / 3600.0,
                    UptimeRate = d.TotalRunningSeconds > 0
                        ? (DateTime.Now - d.CreationTime).TotalSeconds > 0
                            ? d.TotalRunningSeconds / (DateTime.Now - d.CreationTime).TotalSeconds * 100
                            : 0
                        : 0,
                    d.Description,
                    d.CreationTime
                }),
                GeneratedAt = DateTime.Now,
                ReportTitle = "设备状态报表",
                CompanyName = "DCS WebHMI",
                ReportPeriod = deviceRequest.StartDate.HasValue && deviceRequest.EndDate.HasValue
                    ? $"{deviceRequest.StartDate:yyyy-MM-dd} 至 {deviceRequest.EndDate:yyyy-MM-dd}"
                    : "全部时间"
            };
        }

        public override async Task<ReportMetadata> GetMetadataAsync()
        {
            return await Task.FromResult(new ReportMetadata
            {
                ReportType = SupportedReportType,
                DisplayName = "设备状态报表",
                Description = "生成设备状态统计报表，包括设备状态分布、运行时长、故障统计等",
                SupportedFormats = new List<ExportFormat>
                {
                    ExportFormat.Pdf,
                    ExportFormat.Excel,
                    ExportFormat.Csv
                },
                RequiredParameters = new List<string>(),
                LastUpdated = DateTime.Now
            });
        }
    }
}