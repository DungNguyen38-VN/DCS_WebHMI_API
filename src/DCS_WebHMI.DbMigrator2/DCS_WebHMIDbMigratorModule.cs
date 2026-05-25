using Volo.Abp.Autofac;
using Volo.Abp.Modularity;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;
using DCS_WebHMI.EntityFrameworkCore.DCS_WebHmi;

namespace DCS_WebHMI.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(DCS_WebHMIEntityFrameworkCoreModule)
)]
public class DCS_WebHMIDbMigratorModule : AbpModule
{
}