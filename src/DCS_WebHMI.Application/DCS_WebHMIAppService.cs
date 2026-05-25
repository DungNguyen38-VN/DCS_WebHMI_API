using System;
using System.Collections.Generic;
using System.Text;
using DCS_WebHMI.Localization;
using Volo.Abp.Application.Services;

namespace DCS_WebHMI;

/* Inherit your application services from this class.
 */
public abstract class DCS_WebHMIAppService : ApplicationService
{
    protected DCS_WebHMIAppService()
    {
        LocalizationResource = typeof(DCS_WebHMIResource);
    }
}
