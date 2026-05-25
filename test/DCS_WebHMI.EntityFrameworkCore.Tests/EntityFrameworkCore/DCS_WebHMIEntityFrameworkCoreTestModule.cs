
using DCS_WebHMI.EntityFrameworkCore;
using DCS_WebHMI.EntityFrameworkCore.ADH;
// 引入PRDB/ADH的EF Core模块（替换为实际命名空间）
using DCS_WebHMI.EntityFrameworkCore.PRDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.Uow;

namespace DCS_WebHMI.EntityFrameworkCore;

[DependsOn(
    typeof(DCS_WebHMIApplicationTestModule),
    typeof(DCS_WebHMIEntityFrameworkCoreModule)
    // 新增PRDB/ADH业务模块依赖
    //typeof(PRDBEntityFrameworkCoreModule),
    //typeof(ADHEntityFrameworkCoreModule)
)]
public class DCS_WebHMIEntityFrameworkCoreTestModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // 原有配置保持不变
        Configure<FeatureManagementOptions>(options =>
        {
            options.SaveStaticFeaturesToDatabase = false;
            options.IsDynamicFeatureStoreEnabled = false;
        });
        Configure<PermissionManagementOptions>(options =>
        {
            options.SaveStaticPermissionsToDatabase = false;
            options.IsDynamicPermissionStoreEnabled = false;
        });
        Configure<SettingManagementOptions>(options =>
        {
            options.SaveStaticSettingsToDatabase = false;
            options.IsDynamicSettingStoreEnabled = false;
        });

        context.Services.AddAlwaysDisableUnitOfWorkTransaction();

        // 核心：配置Oracle数据库连接（PRDB/ADH）
        Configure<AbpDbContextOptions>(options =>
        {
            options.Configure(ctx =>
            {
                // 全局Oracle配置（适配Oracle EF Core驱动）
                ctx.UseOracle(builder =>
                {
                    builder.UseOracleSQLCompatibility("19"); // 适配Oracle 19c（根据实际版本调整）
                    builder.MigrationsHistoryTable("__EFMigrationsHistory", ctx.ConnectionInfo.Schema); // 指定迁移表Schema
                });
            });
            // 为PRDB/ADH的DbContext单独配置（如果有独立连接字符串）
            options.Configure<PRDBDbContext>(dbOpts =>
            {
                dbOpts.UseOracle(
                    "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=ORCL)));User Id=PRDB_TEST;Password=123456;",
                    builder => builder.MigrationsAssembly(typeof(PRDBEntityFrameworkCoreModule).Assembly.FullName)
                );
            });
            options.Configure<ADHDbContext>(dbOpts =>
            {
                dbOpts.UseOracle(
                    "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=ORCL)));User Id=ADH_TEST;Password=123456;",
                    builder => builder.MigrationsAssembly(typeof(ADHEntityFrameworkCoreModule).Assembly.FullName)
                );
            });
        });
    }
}