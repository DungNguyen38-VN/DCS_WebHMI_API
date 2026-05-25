using DCS_WebHMI.EntityFrameworkCore;
using DCS_WebHMI.EntityFrameworkCore.PRDB;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.Modularity;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;

namespace DCS_WebHMI;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(DCS_WebHMIApplicationModule),
    typeof(DCS_WebHMIDomainTestModule),
    typeof(AbpOpenIddictEntityFrameworkCoreModule),
    typeof(AbpIdentityEntityFrameworkCoreModule),
    typeof(AbpSettingManagementEntityFrameworkCoreModule),
    typeof(AbpAuditLoggingEntityFrameworkCoreModule),
    typeof(DCS_WebHMIEntityFrameworkCoreModule)
)]
public class DCS_WebHMIApplicationTestModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpDbContextOptions>(options =>
        {
            // --------------------------
            // 1. 你的业务库 PRDBContext
            // --------------------------
            options.Configure<PRDBContext>(opt =>
            {
                opt.DbContextOptions.UseInMemoryDatabase("DCS_WebHMI_TestDb");
            });

            // --------------------------
            // 2. ABP SettingManagement
            // --------------------------
            options.Configure<SettingManagementDbContext>(opt =>
            {
                opt.DbContextOptions.UseInMemoryDatabase("DCS_WebHMI_TestDb");
            });

            // --------------------------
            // 3. ABP IdentityDbContext
            // --------------------------
            options.Configure<IdentityDbContext>(opt =>
            {
                opt.DbContextOptions.UseInMemoryDatabase("DCS_WebHMI_TestDb");
            });

            // --------------------------
            // 4. ABP OpenIddictDbContext
            // --------------------------
            options.Configure<OpenIddictDbContext>(opt =>
            {
                opt.DbContextOptions.UseInMemoryDatabase("DCS_WebHMI_TestDb");
            });
        });
    }
}