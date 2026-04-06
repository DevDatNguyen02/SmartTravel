using SmartTravel.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace SmartTravel.Permissions;

public class SmartTravelPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(SmartTravelPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(SmartTravelPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<SmartTravelResource>(name);
    }
}
