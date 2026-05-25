using Microsoft.Extensions.Localization;
using DCS_WebHMI.Localization;
using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;

namespace DCS_WebHMI.Web;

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
