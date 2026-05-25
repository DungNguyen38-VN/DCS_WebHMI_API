using DCS_WebHMI.Domain.Dashboard;
using DCS_WebHMI.Domain.Defect;
using DCS_WebHMI.Domain.DisturbanceRepository;
using DCS_WebHMI.Domain.MonthProduction;
using DCS_WebHMI.Domain.MV;
using DCS_WebHMI.Domain.RollReport;
using DCS_WebHMI.EntityFrameworkCore.ADH;
using DCS_WebHMI.EntityFrameworkCore.PRDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Oracle;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.Modularity;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
//using Autofac;
//using Autofac.Extensions.DependencyInjection;


namespace DCS_WebHMI.EntityFrameworkCore;

[DependsOn(
    typeof(DCS_WebHMIDomainModule),
    typeof(AbpEntityFrameworkCoreOracleModule),
    typeof(AbpAuditLoggingEntityFrameworkCoreModule),
    typeof(AbpBackgroundJobsEntityFrameworkCoreModule),
    typeof(AbpFeatureManagementEntityFrameworkCoreModule),
    typeof(AbpIdentityEntityFrameworkCoreModule),
    typeof(AbpOpenIddictEntityFrameworkCoreModule),
    typeof(AbpPermissionManagementEntityFrameworkCoreModule),
    typeof(AbpSettingManagementEntityFrameworkCoreModule),
    typeof(AbpTenantManagementEntityFrameworkCoreModule)
)]
public class DCS_WebHMIEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // 配置 Oracle
        Configure<AbpDbContextOptions>(options =>
        {
            options.UseOracle();

            // 主库
            options.Configure<DCS_WebHMIDbContext>(db =>
            {
                db.UseOracle(o => o.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19));
            });

            // ✅ 正确配置 ADH
            options.Configure<ADHContext>(db =>
            {
                db.UseOracle(o => o.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19));
            });

            // ✅ 正确配置 PRDB
            options.Configure<PRDBContext>(db =>
            {
                db.UseOracle(o => o.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19));
            });
        });

        // 主库
        context.Services.AddAbpDbContext<DCS_WebHMIDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);
        });

        // ✅ ✅ ✅ 【关键修复】用 ABP 方式注册，才能获取连接字符串
        context.Services.AddAbpDbContext<ADHContext>(options => { });
        context.Services.AddAbpDbContext<PRDBContext>(options => { });

        // 自定义仓储
        context.Services.AddScoped<IDashboardRepository, DashboardRepository>();
        context.Services.AddScoped<IDefectRepository, DefectRepository>();
        context.Services.AddScoped<IMonthProductionRepository, MonthProductionRepository>();
        context.Services.AddScoped<IMVRepository, MVRepository>();
        context.Services.AddScoped<IRollReportRepository, RollReportRepository>();
        context.Services.AddTransient<IDisturbanceRepository, DisturbanceRepository>();

        //var builder = context.Services.GetAutofacBuilder();

        //builder.RegisterType<DashboardRepository>()
        //       .As<IDashboardRepository>()
        //       .InstancePerLifetimeScope();

        //builder.RegisterType<DefectRepository>()
        //       .As<IDefectRepository>()
        //       .InstancePerLifetimeScope();

        //builder.RegisterType<MonthProductionRepository>()
        //       .As<IMonthProductionRepository>()
        //       .InstancePerLifetimeScope();

        //builder.RegisterType<MVRepository>()
        //       .As<IMVRepository>()
        //       .InstancePerLifetimeScope();

        //builder.RegisterType<RollReportRepository>()
        //       .As<IRollReportRepository>()
        //       .InstancePerLifetimeScope();

    }
}