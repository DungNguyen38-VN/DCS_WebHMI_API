using DCS_WebHMI.EntityFrameworkCore;
using DCS_WebHMI.Localization;
using DCS_WebHMI.Web;
using DCS_WebHMI.Web.Menus;
using Localization.Resources.AbpUi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Globalization;
using Volo.Abp;
using Volo.Abp.AspNetCore.TestBase;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.OpenIddict;
using Volo.Abp.UI.Navigation;
using Volo.Abp.Uow;
using Volo.Abp.Validation.Localization;

namespace DCS_WebHMI;

[DependsOn(
    typeof(AbpAspNetCoreTestBaseModule),
    typeof(DCS_WebHMIWebModule),
    typeof(DCS_WebHMIApplicationTestModule),
    typeof(DCS_WebHMIEntityFrameworkCoreTestModule)
)]
public class DCS_WebHMIWebTestModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.PreConfigure<IMvcBuilder>(builder =>
        {
            builder.PartManager.ApplicationParts.Add(new CompiledRazorAssemblyPart(typeof(DCS_WebHMIWebModule).Assembly));
        });

        // 测试环境清理 OpenIddict 配置，避免加密证书错误
        context.Services.GetPreConfigureActions<OpenIddictServerBuilder>().Clear();
        PreConfigure<AbpOpenIddictAspNetCoreOptions>(options =>
        {
            options.AddDevelopmentEncryptionAndSigningCertificate = true;
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // 🔥 核心：测试环境禁用事务，解决 Oracle / 工作单元报错
        context.Services.AddAlwaysDisableUnitOfWorkTransaction();

        ConfigureLocalizationServices(context.Services);
        ConfigureNavigationServices(context.Services);
    }

    private static void ConfigureLocalizationServices(IServiceCollection services)
    {
        var cultures = new List<CultureInfo> { new CultureInfo("en"), new CultureInfo("tr") };
        services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture = new RequestCulture("en");
            options.SupportedCultures = cultures;
            options.SupportedUICultures = cultures;
        });

        services.Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<DCS_WebHMIResource>()
                .AddBaseTypes(
                    typeof(AbpValidationResource),
                    typeof(AbpUiResource)
                );
        });
    }

    private static void ConfigureNavigationServices(IServiceCollection services)
    {
        services.Configure<AbpNavigationOptions>(options =>
        {
            options.MenuContributors.Add(new DCS_WebHMIMenuContributor());
        });
    }
}