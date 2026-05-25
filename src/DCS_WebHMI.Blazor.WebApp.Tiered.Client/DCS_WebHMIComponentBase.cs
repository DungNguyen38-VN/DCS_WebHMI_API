using DCS_WebHMI.Localization;
using Volo.Abp.AspNetCore.Components;

namespace DCS_WebHMI.Blazor.WebApp.Tiered.Client;

public abstract class DCS_WebHMIComponentBase : AbpComponentBase
{
    protected DCS_WebHMIComponentBase()
    {
        LocalizationResource = typeof(DCS_WebHMIResource);
    }
}
