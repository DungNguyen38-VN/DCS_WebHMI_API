using System;
using Volo.Abp.Data;
using Volo.Abp.Modularity;

namespace DCS_WebHMI.MongoDB;

[DependsOn(
    typeof(DCS_WebHMIApplicationTestModule),
    typeof(DCS_WebHMIMongoDbModule)
)]
public class DCS_WebHMIMongoDbTestModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpDbConnectionOptions>(options =>
        {
            options.ConnectionStrings.Default = DCS_WebHMIMongoDbFixture.GetRandomConnectionString();
        });
    }
}
