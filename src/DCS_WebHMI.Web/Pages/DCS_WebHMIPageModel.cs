using DCS_WebHMI.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace DCS_WebHMI.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class DCS_WebHMIPageModel : AbpPageModel
{
    protected DCS_WebHMIPageModel()
    {
        LocalizationResourceType = typeof(DCS_WebHMIResource);
    }
}
