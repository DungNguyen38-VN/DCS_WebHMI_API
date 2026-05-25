using DCS_WebHMI.Cache;
using DCS_WebHMI.EntityFrameworkCore;
using DCS_WebHMI.MultiTenancy;
using Medallion.Threading;
using Medallion.Threading.Redis;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.IO;
using System.Linq;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.AspNetCore.Authentication.JwtBearer;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc.Conventions;
using Volo.Abp.AspNetCore.Mvc.UI.MultiTenancy;
using Volo.Abp.AspNetCore.Serilog;
using Volo.Abp.Autofac;
using Volo.Abp.AutoMapper;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Caching;
using Volo.Abp.Caching.StackExchangeRedis;
using Volo.Abp.DistributedLocking;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Oracle;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.Security.Claims;
using Volo.Abp.SettingManagement;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.Swashbuckle;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using Volo.Abp.VirtualFileSystem;

namespace DCS_WebHMI;

[Area("app")]
[DependsOn(
    typeof(DCS_WebHMIHttpApiModule),
    typeof(DCS_WebHMIApplicationModule),
    typeof(DCS_WebHMIEntityFrameworkCoreModule),
    typeof(AbpEntityFrameworkCoreModule),
    typeof(AbpEntityFrameworkCoreOracleModule),
    typeof(AbpPermissionManagementEntityFrameworkCoreModule),
    typeof(AbpSettingManagementEntityFrameworkCoreModule),
    typeof(AbpFeatureManagementEntityFrameworkCoreModule),
    typeof(AbpBackgroundJobsEntityFrameworkCoreModule),
    typeof(AbpIdentityEntityFrameworkCoreModule),
    typeof(AbpTenantManagementEntityFrameworkCoreModule),
    typeof(AbpAutofacModule),
    typeof(AbpCachingStackExchangeRedisModule),
    typeof(AbpDistributedLockingModule),
    typeof(AbpAspNetCoreMvcUiMultiTenancyModule),
    typeof(AbpAspNetCoreAuthenticationJwtBearerModule),
    typeof(AbpAspNetCoreSerilogModule),
    typeof(AbpSwashbuckleModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpSettingManagementApplicationModule),
    typeof(DCS_WebHMICacheModule),
    typeof(AbpAutoMapperModule)
)]
public class DCS_WebHMIHttpApiHostModule : AbpModule
{
    private IConfiguration _configuration;
    private IWebHostEnvironment _hostingEnvironment;

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        _configuration = context.Services.GetConfiguration();
        _hostingEnvironment = context.Services.GetHostingEnvironment();

        AppContext.SetSwitch("Oracle.EntityFrameworkCore.UseOldBooleanBehavior", false);

        Configure<AbpDbContextOptions>(options =>
        {
            options.Configure(config =>
            {
                config.UseOracle(o =>
                {
                    o.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19);
                });
            });
        });

        ConfigureConventionalControllers();
        ConfigureAuthentication(context, _configuration);
        ConfigureCache();
        ConfigureVirtualFileSystem();
        ConfigureDataProtection(context);
        ConfigureDistributedLocking(context);
        ConfigureCors(context);

        context.Services.AddAbpSwaggerGen(options =>
        {
            options.DocInclusionPredicate((docName, apiDesc) => true);
        });

        // ==============================================
        // 🔥 最终解决方案：全局关闭防伪验证
        // ==============================================
        Configure<MvcOptions>(options =>
        {
            for (int i = options.Filters.Count - 1; i >= 0; i--)
            {
                var filterType = options.Filters[i].GetType().FullName;
                if (filterType.Contains("Antiforgery"))
                {
                    options.Filters.RemoveAt(i);
                }
            }
        });

        context.Services.AddAntiforgery(options =>
        {
            options.HeaderName = "X-XSRF-TOKEN";
            options.SuppressXFrameOptionsHeader = true;
        });
    }

    private void ConfigureCache()
    {
        Configure<AbpDistributedCacheOptions>(options =>
        {
            options.KeyPrefix = "ADH:";
        });
    }

    private void ConfigureVirtualFileSystem()
    {
        if (_hostingEnvironment.IsDevelopment())
        {
            Configure<AbpVirtualFileSystemOptions>(options =>
            {
                options.FileSets.ReplaceEmbeddedByPhysical<DCS_WebHMIDomainSharedModule>(Path.Combine(_hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}DCS_WebHMI.Domain.Shared"));
                options.FileSets.ReplaceEmbeddedByPhysical<DCS_WebHMIDomainModule>(Path.Combine(_hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}DCS_WebHMI.Domain"));
                options.FileSets.ReplaceEmbeddedByPhysical<DCS_WebHMIApplicationContractsModule>(Path.Combine(_hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}DCS_WebHMI.Application.Contracts"));
                options.FileSets.ReplaceEmbeddedByPhysical<DCS_WebHMIApplicationModule>(Path.Combine(_hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}DCS_WebHMI.Application"));
            });
        }
    }

    private void ConfigureConventionalControllers()
    {
        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(
                typeof(DCS_WebHMIApplicationModule).Assembly,
                opts =>
                {
                    opts.UrlControllerNameNormalizer = ctx =>
                        ctx.ControllerName.Replace("AppService", "").ToLower();
                    opts.UrlActionNameNormalizer = context =>
                    {
                        string name = context.Action.ActionMethod.Name;

                        name = name.Replace("Get", "");
                        name = name.Replace("Post", "");
                        name = name.Replace("Create", "");
                        name = name.Replace("Update", "");
                        name = name.Replace("Delete", "");
                        name = name.Replace("Async", "");

                        return name.ToLower();
                    };
                });

            options.ConventionalControllers.Create(typeof(AbpIdentityApplicationModule).Assembly);
            options.ConventionalControllers.Create(typeof(AbpTenantManagementApplicationModule).Assembly);
            options.ConventionalControllers.Create(typeof(AbpPermissionManagementApplicationModule).Assembly);
            options.ConventionalControllers.Create(typeof(AbpSettingManagementApplicationModule).Assembly);
        });
    }

    private void ConfigureAuthentication(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddAbpJwtBearer(options =>
            {
                options.Authority = configuration["AuthServer:Authority"];
                options.RequireHttpsMetadata = configuration.GetValue<bool>("AuthServer:RequireHttpsMetadata");
                options.Audience = "DCS_WebHMI";
            });

        Configure<AbpClaimsPrincipalFactoryOptions>(options =>
        {
            options.IsDynamicClaimsEnabled = true;
        });
    }

    private void ConfigureDataProtection(ServiceConfigurationContext context)
    {
        var dataProtectionBuilder = context.Services.AddDataProtection().SetApplicationName("DCS_WebHMI");
        if (!_hostingEnvironment.IsDevelopment())
        {
            var redis = ConnectionMultiplexer.Connect(_configuration["Redis:Configuration"]!);
            dataProtectionBuilder.PersistKeysToStackExchangeRedis(redis, "DCS_WebHMI-Protection-Keys");
        }
    }

    private void ConfigureDistributedLocking(ServiceConfigurationContext context)
    {
        context.Services.AddSingleton<IDistributedLockProvider>(sp =>
        {
            var connection = ConnectionMultiplexer.Connect(_configuration["Redis:Configuration"]!);
            return new RedisDistributedSynchronizationProvider(connection.GetDatabase());
        });
    }

    private void ConfigureCors(ServiceConfigurationContext context)
    {
        context.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder
                    .WithOrigins(_configuration["App:CorsOrigins"]?
                        .Split(",", StringSplitOptions.RemoveEmptyEntries)
                        .Select(o => o.TrimEnd('/'))
                        .ToArray() ?? Array.Empty<string>())
                    .WithAbpExposedHeaders()
                    .SetIsOriginAllowedToAllowWildcardSubdomains()
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var env = context.GetEnvironment();
        var logger = context.ServiceProvider.GetRequiredService<ILogger<DCS_WebHMIHttpApiHostModule>>();

        logger.LogCritical("🚀 DCS_WebHMI HttpApi Host 启动成功!");

        WriteApiScanLog(context);

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseAbpRequestLocalization();
        app.UseCorrelationId();
        app.MapAbpStaticAssets();
        app.UseRouting();
        app.UseCors();
        app.UseAuthentication();

        if (MultiTenancyConsts.IsEnabled)
        {
            app.UseMultiTenancy();
        }

        app.UseUnitOfWork();
        app.UseDynamicClaims();
        app.UseAuthorization();

        app.UseSwagger();
        app.UseAbpSwaggerUI();

        app.UseAuditing();
        app.UseAbpSerilogEnrichers();
        app.UseConfiguredEndpoints();
        LogAutoApiControllers(context);
        LogGrayApiReasons(context);
        logger.LogInformation("✅ 所有模块 & 服务 & API 加载完成！");
    }

    private void WriteApiScanLog(ApplicationInitializationContext context)
    {
        try
        {
            var logger = context.ServiceProvider.GetRequiredService<ILogger<DCS_WebHMIHttpApiHostModule>>();
            var assembly = typeof(DCS_WebHMIApplicationModule).Assembly;

            logger.LogInformation("==================================================");
            logger.LogInformation("🔍 ABP 自动 API 扫描诊断日志");
            logger.LogInformation("==================================================");
            logger.LogInformation("📦 扫描程序集: {AssemblyName}", assembly.FullName);
            logger.LogInformation("==================================================");

            var types = assembly.GetTypes()
                .Where(t => t.IsPublic && !t.IsAbstract && !t.IsInterface)
                .ToList();

            foreach (var type in types)
            {
                bool isAppService = typeof(IApplicationService).IsAssignableFrom(type);
                var remoteAttr = Attribute.GetCustomAttribute(type, typeof(RemoteServiceAttribute)) as RemoteServiceAttribute;
                bool isRemoteEnabled = true;

                if (remoteAttr != null)
                {
                    isRemoteEnabled = remoteAttr.IsEnabled;
                }

                if (isAppService && isRemoteEnabled)
                {
                    logger.LogInformation("✅ 可生成 API → {ServiceName}", type.Name);
                }
                else if (isAppService && !isRemoteEnabled)
                {
                    logger.LogWarning("❌ 已禁用 API → {ServiceName} (标记 [RemoteService(false)])", type.Name);
                }
                else if (type.Name.EndsWith("AppService"))
                {
                    logger.LogWarning("⚠️ 无法生成 API → {ServiceName} (未继承 IApplicationService)", type.Name);
                }
            }

            logger.LogInformation("==================================================");
            logger.LogInformation("✅ API 扫描完成！");
            logger.LogInformation("==================================================");
        }
        catch (Exception ex)
        {
            var logger = context.ServiceProvider.GetRequiredService<ILogger<DCS_WebHMIHttpApiHostModule>>();
            logger.LogError(ex, "❌ API 诊断日志运行异常");
        }
    }

    private void LogAutoApiControllers(ApplicationInitializationContext context)
    {
        var logger = context.ServiceProvider.GetRequiredService<ILogger<DCS_WebHMIHttpApiHostModule>>();
        var actionProvider = context.ServiceProvider.GetRequiredService<IActionDescriptorCollectionProvider>();

        logger.LogInformation("==================================================");
        logger.LogInformation("🔎 【终极日志】所有已生成的 API 控制器 + 路由");
        logger.LogInformation("==================================================");

        var actions = actionProvider.ActionDescriptors.Items;

        foreach (var action in actions)
        {
            var controller = action.RouteValues["controller"];
            var actionName = action.RouteValues["action"];
            var template = action.AttributeRouteInfo?.Template ?? "无路由";
            var area = action.RouteValues.TryGetValue("area", out var a) ? a : "无区域";

            logger.LogInformation(
                "✅ 已生成API | 区域:{Area} | 控制器:{Controller} | 方法:{Action} | 路由:{Template}",
                area, controller, actionName, template
            );
        }

        logger.LogInformation("==================================================");
        logger.LogInformation("✅ 总计生成API数量：{Count}", actions.Count);
        logger.LogInformation("==================================================");
    }

    private void LogGrayApiReasons(ApplicationInitializationContext context)
    {
        var logger = context.ServiceProvider.GetRequiredService<ILogger<DCS_WebHMIHttpApiHostModule>>();
        var actionProvider = context.ServiceProvider.GetRequiredService<IActionDescriptorCollectionProvider>();

        logger.LogInformation("==================================================");
        logger.LogInformation("🔎 【Swagger 接口变灰 诊断日志】");
        logger.LogInformation("==================================================");

        var actions = actionProvider.ActionDescriptors.Items
            .Where(x =>
            {
                if (x.RouteValues == null) return false;
                if (!x.RouteValues.TryGetValue("controller", out var controllerObj)) return false;
                var controllerName = controllerObj?.ToString();
                return controllerName == "IdentityUserLookup";
            })
            .ToList();

        foreach (var action in actions)
        {
            action.RouteValues.TryGetValue("controller", out var controllerObj);
            string controller = controllerObj?.ToString() ?? "未知控制器";

            action.RouteValues.TryGetValue("action", out var actionObj);
            string actionName = actionObj?.ToString() ?? "未知方法";

            string route = action.AttributeRouteInfo?.Template ?? "无路由";

            string area = "无区域";
            if (action.RouteValues != null && action.RouteValues.TryGetValue("area", out var areaObj))
            {
                area = areaObj?.ToString() ?? "无区域";
            }

            logger.LogInformation("🧩 接口: {Controller}.{Action} | 区域:{Area} | 路由:{Route}", controller, actionName, area, route);
            logger.LogInformation("⚠️ 变灰原因: 此接口需要【登录权限】，未授权时Swagger自动置灰");
            logger.LogInformation("🔑 必须权限: AbpIdentity.Users");
            logger.LogInformation("--------------------------------------------------");
        }

        if (!actions.Any())
        {
            logger.LogWarning("未找到 IdentityUserLookup 接口");
        }
    }
}