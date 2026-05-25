//using DCS_WebHMI.EntityFrameworkCore;
//using Microsoft.AspNetCore.Builder;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Threading.Tasks;
//using Volo.Abp.EntityFrameworkCore;
//using Oracle.EntityFrameworkCore.Infrastructure;
//// 移除了 Abp.Castle.Logging.Log4Net 和 Castle.Facilities.Logging 的引用

//namespace DCS_WebHMI;

//public class Program
//{
//    public async static Task<int> Main(string[] args)
//    {
//        try
//        {
//            Console.WriteLine("Starting DCS_WebHMI.HttpApi.Host...");

//            var builder = WebApplication.CreateBuilder(args);

//            // 正确的配置方式：使用 .NET 官方扩展包
//            builder.Logging.AddLog4Net();

//            // 配置 Oracle 及 EF Core 拦截器
//            builder.Services.Configure<AbpDbContextOptions>(options =>
//            {
//                //options.UseOracle();


//                options.Configure(context =>
//                {
//                    // ✅ 这个是 EF Core 通用配置（不是 Oracle）
//                    context.DbContextOptions
//                        .EnableSensitiveDataLogging()
//                        .EnableDetailedErrors()
//                        .LogTo(
//                            Console.WriteLine,
//                            new[]
//                            {
//                    DbLoggerCategory.Migrations.Name,
//                    DbLoggerCategory.Database.Command.Name
//                            },
//                            LogLevel.Information
//                        );

//                    // ✅ 这个才是 Oracle 专用配置
//                    context.UseOracle();
//                });


//                options.Configure(context =>
//                {
//                    var builderOptions = context.DbContextOptions;
//                    //builderOptions.AddInterceptors(new OracleBooleanQueryInterceptor());
//                });
//            });

//            builder.Host.AddAppSettingsSecretsJson()
//                        .UseAutofac();

//            // 只需要添加一次 ABP 应用程序
//            await builder.AddApplicationAsync<DCS_WebHMIHttpApiHostModule>();

//            var app = builder.Build();
//            await app.InitializeApplicationAsync();
//            await app.RunAsync();

//            return 0;
//        }
//        catch (Exception ex)
//        {
//            if (ex is HostAbortedException)
//            {
//                throw;
//            }

//            Console.WriteLine($"Host terminated unexpectedly: {ex}");
//            return 1;
//        }
//    }
//}




using DCS_WebHMI.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore;
using Oracle.EntityFrameworkCore.Infrastructure;

namespace DCS_WebHMI;

public class Program
{
    public async static Task<int> Main(string[] args)
    {
        try
        {
            Console.WriteLine("Starting DCS_WebHMI.HttpApi.Host...");

            var builder = WebApplication.CreateBuilder(args);
            builder.Logging.AddLog4Net();

            // Oracle 配置
            builder.Services.Configure<AbpDbContextOptions>(options =>
            {
                options.Configure(context =>
                {
                    context.UseOracle(oracleOptions =>
                    {
                        oracleOptions.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19);
                    });
                    context.DbContextOptions
                        .EnableSensitiveDataLogging()
                        .EnableDetailedErrors();
                });
            });

            // ⛔ 重要：Program.cs 里 不要 重复配置 CORS！
            // 你的模块里已经有了，重复会导致不生效！

            builder.Host
                .AddAppSettingsSecretsJson()
                .UseAutofac();

            await builder.AddApplicationAsync<DCS_WebHMIHttpApiHostModule>();
            var app = builder.Build();

            await app.InitializeApplicationAsync();

            // ⛔ 绝对不要在这里写 app.UseCors()
            // ⛔ 绝对不要在 RunAsync 之后写任何代码！

            await app.RunAsync();
            return 0;
        }
        catch (Exception ex)
        {
            if (ex is HostAbortedException)
                throw;

            Console.WriteLine($"Host terminated unexpectedly: {ex}");
            return 1;
        }
    }
}