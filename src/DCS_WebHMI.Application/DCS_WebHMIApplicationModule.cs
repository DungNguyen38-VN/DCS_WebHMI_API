using Volo.Abp.Account;
using Volo.Abp.AutoMapper;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;
using Microsoft.Extensions.DependencyInjection;
using DCS_WebHMI.Excel;
using DCS_WebHMI.pdf;

namespace DCS_WebHMI;

[DependsOn(
    typeof(DCS_WebHMIDomainModule),
    typeof(AbpAccountApplicationModule),
    typeof(DCS_WebHMIApplicationContractsModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpFeatureManagementApplicationModule),
    typeof(AbpSettingManagementApplicationModule),
    typeof(AbpAutoMapperModule)
)]
public class DCS_WebHMIApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // ================================
        // ✅ 只保留 AutoMapper（关闭严格校验）
        // ================================
        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<DCS_WebHMIApplicationModule>(validate: false);
        });

        // ================================
        // ✅ 注册服务
        // ================================
        context.Services.AddTransient<IExcelReportService, NpoiExcelReportService>();
        context.Services.AddTransient<IPdfReportService, QuestPdfReportService>();
    }
}