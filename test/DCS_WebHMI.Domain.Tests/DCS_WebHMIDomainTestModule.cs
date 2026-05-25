using Volo.Abp.Modularity;

namespace DCS_WebHMI;

[DependsOn(
    typeof(DCS_WebHMIDomainModule),
    typeof(DCS_WebHMITestBaseModule)
)]
public class DCS_WebHMIDomainTestModule : AbpModule
{

}
