// DCS_WebHMI.ReportGenerator/DCS_WebHMIReportGeneratorModule.cs
using DCS_WebHMI.ReportGenerator.Exporters.Excel;
using DCS_WebHMI.ReportGenerator.Exporters.Pdf;
using DCS_WebHMI.ReportGenerator.Reports;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;
using System;
using System.IO;
using Volo.Abp.BackgroundJobs;

namespace DCS_WebHMI.ReportGenerator
{
    [DependsOn(
        typeof(DCS_WebHMIDomainModule),
        typeof(AbpBackgroundJobsModule)
    )]
    public class DCS_WebHMIReportGeneratorModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            // 注册导出器
            context.Services.AddTransient<IPdfExporter, QuestPdfExporter>();
            context.Services.AddTransient<IExcelExporter, EPPlusExcelExporter>();
            context.Services.AddTransient<ICsvExporter, CsvExporter>();

            // 注册报表生成器
            context.Services.AddTransient<IReportGenerator, DeviceReportGenerator>();
            context.Services.AddTransient<IReportGenerator, ProductionReportGenerator>();
            context.Services.AddTransient<IReportGenerator, MaintenanceReportGenerator>();

            // 注册工厂
            context.Services.AddTransient<IReportGeneratorFactory, ReportGeneratorFactory>();

            // 配置选项
            Configure<ReportGeneratorOptions>(options =>
            {
                options.TemplatePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Templates/Reports"
                );
                options.MaxExportRows = 10000;
                options.EnableCache = true;
                options.CacheExpirationMinutes = 30;
            });
        }
    }
}