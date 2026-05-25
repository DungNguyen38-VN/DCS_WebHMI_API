using Volo.Abp.Settings;

namespace DCS_WebHMI.Settings;

public class DCS_WebHMISettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(DCS_WebHMISettings.MySetting1));
    }
}
