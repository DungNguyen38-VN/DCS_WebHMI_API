using Microsoft.Extensions.DependencyInjection;
using Volo.Abp;
using Volo.Abp.Authorization;
using Volo.Abp.Autofac;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.Data;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.Threading;

namespace DCS_WebHMI;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpTestBaseModule),
    typeof(AbpAuthorizationModule),
    typeof(AbpBackgroundJobsAbstractionsModule)
)]
public class DCS_WebHMITestBaseModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
    //        public override void PreConfigureServices(ServiceConfigurationContext context)
    //{
    //    // 🔥 完全禁用 PermissionManagement 模块
    //    SkipModule(typeof(Volo.Abp.PermissionManagement.AbpPermissionManagementDomainModule));
    //    SkipModule(typeof(Volo.Abp.PermissionManagement.AbpPermissionManagementApplicationModule));
    //}
    // 禁用后台作业
    Configure<AbpBackgroundJobOptions>(options =>
        {
            options.IsJobExecutionEnabled = false;
        });

        // 测试环境：完全跳过权限系统
        context.Services.AddAlwaysAllowAuthorization();

        // 🔥 强制禁用动态权限存储（解决报错）
        Configure<PermissionManagementOptions>(opt =>
        {
            opt.IsDynamicPermissionStoreEnabled = false;
        });
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        // 🔥 关键：不执行 SeedData，避免加载权限种子
        // 直接注释掉 / 删除 SeedTestData(context);
    }

    private static void SeedTestData(ApplicationInitializationContext context)
    {
        // 留空即可
    }
}