using Volo.Abp.Modularity;

namespace DCS_WebHMI;

/* Inherit from this class for your domain layer tests. */
public abstract class DCS_WebHMIDomainTestBase<TStartupModule> : DCS_WebHMITestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
