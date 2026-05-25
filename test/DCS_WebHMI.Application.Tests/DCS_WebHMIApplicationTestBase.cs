using Volo.Abp.Modularity;

namespace DCS_WebHMI;

public abstract class DCS_WebHMIApplicationTestBase<TStartupModule> : DCS_WebHMITestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
