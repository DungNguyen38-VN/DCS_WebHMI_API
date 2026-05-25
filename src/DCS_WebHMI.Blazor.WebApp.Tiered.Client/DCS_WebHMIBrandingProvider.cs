using Microsoft.Extensions.Localization;
using DCS_WebHMI.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace DCS_WebHMI.Blazor.WebApp.Tiered.Client;

[Dependency(ReplaceServices = true)]
public class DCS_WebHMIBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<DCS_WebHMIResource> _localizer;

    public DCS_WebHMIBrandingProvider(IStringLocalizer<DCS_WebHMIResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
