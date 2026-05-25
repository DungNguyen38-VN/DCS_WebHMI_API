using DCS_WebHMI.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace DCS_WebHMI.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(DCS_WebHMIEntityFrameworkCoreModule),
    typeof(DCS_WebHMIApplicationContractsModule)
    )]
public class DCS_WebHMIDbMigratorModule : AbpModule
{
}
