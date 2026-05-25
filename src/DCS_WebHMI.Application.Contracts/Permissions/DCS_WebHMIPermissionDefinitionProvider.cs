using DCS_WebHMI.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace DCS_WebHMI.Permissions;

public class DCS_WebHMIPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(DCS_WebHMIPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(DCS_WebHMIPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<DCS_WebHMIResource>(name);
    }
}
