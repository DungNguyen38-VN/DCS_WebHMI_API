using DCS_WebHMI.Report.Fonts;
using DCS_WebHMI.Report.Template;
using Microsoft.Extensions.DependencyInjection;
using PdfSharp.Fonts;
using System;
using System.IO;
using Volo.Abp;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace DCS_WebHMI.Report;

[DependsOn(
    typeof(DCS_WebHMIApplicationContractsModule),
    typeof(DCS_WebHMIDomainModule)
)]
public class DCSWebHMIReportModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<DCSWebHMIReportModule>("DCS_WebHMI.Report");
        });



        // 报表服务注册
        context.Services.AddSingleton<IReportTemplateManager, ReportTemplateManager>();
        context.Services.AddTransient<IPdfReportGenerator, MigraDocPdfReportGenerator>();
        context.Services.AddTransient<IExcelReportGenerator, ExcelReportGenerator>();
        context.Services.AddTransient<IXmlReportGenerator, XmlReportGenerator>();
        context.Services.AddTransient<IReportService, ReportService>();

        context.Services.AddSingleton<UniversalFontResolver>();
        //context.Services.AddTransient<FontInitializer>();
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {

        var fontResolver = context.ServiceProvider.GetRequiredService<UniversalFontResolver>();
        GlobalFontSettings.FontResolver = fontResolver;

        var templateManager = context.ServiceProvider.GetRequiredService<IReportTemplateManager>();
        templateManager.LoadTemplatesAsync().GetAwaiter().GetResult();
    }
}