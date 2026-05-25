using System;
using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Volo.Abp;
using Volo.Abp.Modularity;
using Volo.Abp.TextTemplating;
using Volo.Abp.VirtualFileSystem;

namespace DCS_WebHMI.Report;

[DependsOn(
    typeof(DCSWebHMIApplicationContractsModule),
    typeof(DCSWebHMIDomainModule),
    typeof(AbpTextTemplatingModule)
)]
public class DCSWebHMIReportModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // 配置虚拟文件系统
        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<DCSWebHMIReportModule>("DCS_WebHMI.Report");
        });

        // 配置文本模板
        Configure<AbpTextTemplatingOptions>(options =>
        {
            options.DefaultCulture = "zh-Hans";
        });

        // 注册报表服务
        context.Services.AddSingleton<IReportTemplateManager, ReportTemplateManager>();
        context.Services.AddTransient<IPdfReportGenerator, PdfReportGenerator>();
        context.Services.AddTransient<IExcelReportGenerator, ExcelReportGenerator>();
        context.Services.AddTransient<IXmlReportGenerator, XmlReportGenerator>();
        context.Services.AddTransient<IReportService, ReportService>();

        // 配置QuestPDF许可证
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        // 初始化模板管理器
        var templateManager = context.ServiceProvider.GetRequiredService<IReportTemplateManager>();
        templateManager.LoadTemplatesAsync().GetAwaiter().GetResult();
    }
}